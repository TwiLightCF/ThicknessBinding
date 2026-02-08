using Logging;
using PLCLibrary.Manager;
using PLCLibrary.Parameter;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThicknessBinding.BLL;
using ThicknessBinding.Data;
using ThicknessBinding.HiokiEnum;
using ThicknessBinding.CustomControl;
using SoftLogin;

namespace ThicknessBinding
{
    public partial class MainForm : Form
    {
        #region 构造函数

        public MainForm()
        {
            InitializeComponent();
            CreateShortcut();
        }
        #endregion

        #region 桌面创建快捷方式
        /// <summary>
        /// 桌面创建快捷方式
        /// </summary>
        static void CreateShortcut()
        {
            try
            {
                // 检查桌面上是否已存在快捷方式
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                string shortcutPath = Path.Combine(desktopPath, "称重数据绑定软件.lnk");
                if (!File.Exists(shortcutPath))//如果桌面没有快捷方式，则创建
                {
                    // 获取当前应用程序的可执行文件路径
                    string targetPath = System.Reflection.Assembly.GetExecutingAssembly().Location;

                    // 创建WshShell对象
                    IWshRuntimeLibrary.WshShell shell = new IWshRuntimeLibrary.WshShell();
                    IWshRuntimeLibrary.IWshShortcut shortcut = (IWshRuntimeLibrary.IWshShortcut)shell.CreateShortcut(shortcutPath);

                    // 设置快捷方式属性
                    shortcut.TargetPath = targetPath;
                    shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
                    shortcut.Description = "应用程序描述";
                    shortcut.IconLocation = targetPath + ",0"; // 使用应用程序自身的图标

                    // 保存快捷方式
                    shortcut.Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }
        #endregion

        #region 字段和属性

        private MesManager mesManager;
        //设备字典
        private Dictionary<string, ScannerManager> scannerManager = new Dictionary<string, ScannerManager>();
        private string[] scannerName = { "scanner1", "scanner2" };
        private ExportDataManager exportData = new ExportDataManager();
        private CodeDataManager codeDataManager;
        private StandardSavingManager standardSavingManager = new StandardSavingManager();
        private LogManager log = new LogManager();
        private IniConfigManager iniConfigManager = new IniConfigManager();
        //配置参数集合
        //private List<IniData> iniDatas = new List<IniData>();
        private List<SaveSqlData> saveSqlDatasMainShow = new List<SaveSqlData>();
        private List<SaveSqlData> saveSqlDatasManualShow = new List<SaveSqlData>();
        private List<SaveSqlData> saveSqlDatasQueryShow = new List<SaveSqlData>();
        private List<VoltData> vDatas = new List<VoltData>();
        private List<VoltData> vQueryDatas = new List<VoltData>();
        //private BT3562Manager bT3562Manager = new BT3562Manager();
        private BT3562Manager bT3562Manager;

        //工艺标准文件列表
        private List<string> standardList;
        //工艺标准保存目录
        private string standardPath = Application.StartupPath + "\\Standard";
        //工艺标准数据
        private List<StandardData> standardDatas = new List<StandardData>();
        //自动运行Flag
        private bool AutoFlag = false;
        private bool bT3562AFlag = false;
        private bool PLCFlag = false;
        private bool sqlFlag = false;
        //自动运行线程信号
        private CancellationTokenSource cts;
        #endregion

        #region Load

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetTabPageEditable(tbPage_Setting, false);
            //初始化
            InitSetting();

            //连接设备
            ConnectPLC();
            ConnectDevices();

            //秒表
            Task.Run(new Action(() =>
            {
                Time();
            }));
        }
        #endregion

        #region 设置页面可编辑模式

        /// <summary>
        /// 设置页面可编辑模式
        /// </summary>
        /// <param name="tabPage"></param>
        /// <param name="editable"></param>
        private void SetTabPageEditable(TabPage tabPage, bool editable)
        {
            foreach (Control ctrl in tabPage.Controls)
            {
                ctrl.Enabled = editable;
            }
        }
        #endregion

        #region 连接设备

        /// <summary>
        /// 连接设备
        /// </summary>
        private void ConnectDevices()
        {
            mesManager = new MesManager(GetSetting("接口地址"));
            scannerManager.Add(scannerName[0], new ScannerManager(GetSetting("1号扫码器IP"), Convert.ToInt32(GetSetting("1号扫码器Port"))));
            scannerManager.Add(scannerName[1], new ScannerManager(GetSetting("2号扫码器IP"), Convert.ToInt32(GetSetting("2号扫码器Port"))));

            bT3562Manager = new BT3562Manager(new SerialParam()
            {
                PortName = cb_SerialPortName.Text.Trim(),
                BaudRate = int.Parse(cb_BaudRate.Text.Trim()),
                Parity = cb_Parity.Text.Trim(),
                DataBits = int.Parse(cb_DataBits.Text.Trim()),
                StopBits = cb_StopBits.Text.Trim()
            });
            //连接内阻仪
            Task.Run(new Action(() =>
            {
                try
                {
                    Enum.TryParse(cmbBox_SelectVRange.SelectedItem.ToString(), out VoltRange vrange);
                    Enum.TryParse(cmbBox_SelectRRange.SelectedItem.ToString(), out ResRange rrange);
                    if (bT3562Manager.BT3562Connect(vrange, rrange))
                    {
                        log.AutoAddlog("内阻仪连接成功！", 0);
                        log.ManualAddlog("内阻仪连接成功！", 0);
                        log.VAddlog("内阻仪连接成功！", 0);
                        gp_Data.Enabled = true;
                        gb_V.Enabled = true;
                        bT3562AFlag = true;
                    }
                    else
                    {
                        log.AutoAddlog("内阻仪连接失败。", 2);
                        log.ManualAddlog("内阻仪连接失败。", 2);
                        log.VAddlog("内阻仪连接失败。", 2);
                        gp_Data.Enabled = false;
                        gb_V.Enabled = true;
                        bT3562AFlag = false;
                    }
                }
                catch (Exception ex)
                {
                    log.AutoAddlog("内阻仪连接失败：" + ex.Message, 2);
                    log.ManualAddlog("内阻仪连接失败：" + ex.Message, 2);
                    log.VAddlog("内阻仪连接失败：" + ex.Message, 2);
                    gp_Data.Enabled = false;
                    gb_V.Enabled = true;
                    bT3562AFlag = false;
                }
            }));
            //连接数据库
            Task.Run(new Action(() =>
            {
                try
                {
                    string receive = codeDataManager.SQLConnectTest(GetSetting("数据库数据表"), "sid", out bool result);
                    if (result)
                    {
                        log.AutoAddlog("数据库连接成功！", 0);
                        log.ManualAddlog("数据库连接成功！", 0);
                        log.VAddlog("数据库连接成功！", 0);
                        gp_Data.Enabled = true;
                        sqlFlag = true;
                    }
                    else
                    {
                        log.AutoAddlog("数据库连接失败：" + receive, 2);
                        log.ManualAddlog("数据库连接失败：" + receive, 2);
                        log.VAddlog("数据库连接失败：" + receive, 2);
                        gp_Data.Enabled = false;
                        sqlFlag = false;
                    }
                }
                catch (Exception ex)
                {
                    log.AutoAddlog("数据库连接失败：" + ex.Message, 2);
                    log.ManualAddlog("数据库连接失败：" + ex.Message, 2);
                    log.VAddlog("数据库连接失败：" + ex.Message, 2);
                    gp_Data.Enabled = false;
                    sqlFlag = false;
                }
            }));
            //连接扫码器1
            Task.Run(new Action(() =>
            {
                try
                {
                    string receive = scannerManager[scannerName[0]].ScannerConnect();
                    if (scannerManager[scannerName[0]].IsOpen)
                    {
                        log.AutoAddlog("扫码器1连接成功！", 0);
                    }
                    else
                    {
                        log.AutoAddlog("扫码器1连接失败：" + receive, 2);
                    }
                }
                catch (Exception ex)
                {
                    log.AutoAddlog("扫码器1连接异常：" + ex.Message, 2);
                }
            }));
            //连接扫码器2
            Task.Run(new Action(() =>
            {
                try
                {
                    string receive = scannerManager[scannerName[1]].ScannerConnect();
                    if (scannerManager[scannerName[1]].IsOpen)
                    {
                        log.AutoAddlog("扫码器2连接成功！", 0);
                    }
                    else
                    {
                        log.AutoAddlog("扫码器2连接失败：" + receive, 2);
                    }
                }
                catch (Exception ex)
                {
                    log.AutoAddlog("扫码器2连接异常：" + ex.Message, 2);
                }
            }));
        }
        #endregion

        #region 初始化UI参数

        /// <summary>
        /// 初始化UI参数
        /// </summary>
        private void InitSetting()
        {
            //日志初始化
            log = new LogManager(list_Auto, list_Manual, list_Query, lv_VInfo);
            //内阻仪初始化配置选项
            cb_SerialPortName.DataSource = SerialPort.GetPortNames();
            cb_BaudRate.DataSource = new int[] { 4800, 9600, 19200, 38400 };
            cb_DataBits.DataSource = new int[] { 8 };
            cb_StopBits.DataSource = Enum.GetNames(typeof(StopBits));
            cb_Parity.DataSource = Enum.GetNames(typeof(Parity));
            cmbBox_SelectVRange.DataSource = Enum.GetNames(typeof(VoltRange));
            cmbBox_SelectRRange.DataSource = Enum.GetNames(typeof(ResRange));
            //界面初始化
            dgv_DataInfo.AutoGenerateColumns = false;
            dgv_DataInfo.DataSource = saveSqlDatasMainShow;
            dgv_ManualData.AutoGenerateColumns = false;
            dgv_ManualData.DataSource = saveSqlDatasManualShow;
            dgv_QueryData.AutoGenerateColumns = false;
            dgv_QueryData.DataSource = saveSqlDatasQueryShow;
            dgv_StandardData.AutoGenerateColumns = false;
            dgv_StandardData.DataSource = standardDatas;
            dgv_VData.AutoGenerateColumns = false;
            dgv_VData.DataSource = vDatas;
            dgv_VQueryData.AutoGenerateColumns = false;
            dgv_VQueryData.DataSource = vQueryDatas;
            //标准下拉框
            standardList = standardSavingManager.GetAvailableTemplates(standardPath);
            cbb_SelectStandardName.DataSource = new List<string>(standardList);
            LoadAllStandardData();
            //数据库初始化
            string Constr = $"Data Source={GetSetting("数据库IP")};Initial Catalog={GetSetting("数据库名")};Integrated Security=True";
            codeDataManager = new CodeDataManager(Constr);
            //初始化控件参数
            foreach (var item in panel_gbBoxSetting.Controls)
            {
                if (item is GroupBox)
                {
                    LoadSetting(item);
                }
            }
            LoadSetting(gbBox_tmpRange);
            LoadSetting(gb_TestShow);
            BindControlEvents(panel_gbBoxSetting);
            BindControlEvents(gbBox_tmpRange);
            BindControlEvents(gb_TestShow);
        }

        #endregion

        #region 连接PLC
        /// <summary>
        /// 连接PLC
        /// </summary>
        private void ConnectPLC()
        {
            PlcManager.CreatePLC("OmronProtocol", "欧姆龙PLC1", new OmronTCPParameter(GetSetting("IP"), Convert.ToInt32(GetSetting("Port"))));
            //PlcManager.CreatePLC("OmronProtocol", "欧姆龙PLC1", new OmronTCPParameter("IP", Convert.ToInt32(123)));
            Task.Run(() =>
            {
                foreach (var plcName in PlcManager.Plcs)
                {
                    try
                    {
                        if (PlcManager.Plcs[plcName.Key].Connect())
                        {
                            if (PlcManager.Plcs[plcName.Key].Read(GetSetting("心跳信号地址"), out short result))
                            {
                                log.AutoAddlog($"{plcName.Key}连接成功，心跳当前值为：{result}", 0);
                                PLCFlag = true;
                                PLCHeart();
                            }
                            else
                            {
                                log.AutoAddlog($"{plcName.Key}连接失败：未读到心跳值！", 2);
                                PLCFlag = false;
                                btn_PLCConnnect.BackColor = Color.Red;
                            }
                        }
                        else
                        {
                            PLCFlag = false;
                            btn_PLCConnnect.BackColor = Color.Red;
                            log.AutoAddlog($"{plcName.Key}连接失败！", 2);
                        }
                    }
                    catch (Exception ex)
                    {
                        log.AutoAddlog($"{plcName.Key}连接异常：" + ex.Message, 2);
                        PLCFlag = false;
                        btn_PLCConnnect.BackColor = Color.Red;
                    }
                }
            });
        }

        #endregion

        #region PLC心跳
        /// <summary>
        /// PLC心跳
        /// </summary>
        private void PLCHeart()
        {
            string pLCHeartAdr = "";
            short strPLCHeartValue = 0;
            try
            {
                pLCHeartAdr = GetSetting("心跳信号地址");
                strPLCHeartValue = Convert.ToInt16(GetSetting("心跳信号值"));
                if (!PlcManager.Plcs["欧姆龙PLC1"].Write(pLCHeartAdr, strPLCHeartValue))
                {
                    log.AutoAddlog($"PLC心跳{GetSetting("心跳信号地址")}置{strPLCHeartValue}失败", 2);
                    return;
                }
            }
            catch (Exception ex)
            {
                log.AutoAddlog("PLC心跳异常" + ex.Message, 2);
                return;
            }
            while (true)
            {
                try
                {
                    Thread.Sleep(200);
                    if (PlcManager.Plcs["欧姆龙PLC1"].Read(pLCHeartAdr, out short result))
                    {
                        if (result == 1)
                        {
                            btn_PLCConnnect.BackColor = Color.PeachPuff;
                            Thread.Sleep(200);

                            if (PlcManager.Plcs["欧姆龙PLC1"].Write(pLCHeartAdr, strPLCHeartValue))
                            {
                                btn_PLCConnnect.BackColor = Color.GreenYellow;
                                continue;
                            }
                            else
                            {
                                PLCFlag = false;
                                btn_PLCConnnect.BackColor = Color.Red;
                                log.AutoAddlog($"PLC心跳{GetSetting("心跳信号地址")}置{strPLCHeartValue}失败", 2);
                                break;
                            }
                        }
                        else
                        {
                            Thread.Sleep(200);
                            continue;
                        }
                    }
                    else
                    {
                        PLCFlag = false;
                        btn_PLCConnnect.BackColor = Color.Red;
                        log.AutoAddlog($"读取PLC心跳{GetSetting("心跳信号地址")}失败", 2);
                        break;
                    }
                }
                catch (Exception ex)
                {
                    PLCFlag = false;
                    btn_PLCConnnect.BackColor = Color.Red;
                    log.AutoAddlog("PLC心跳异常:" + ex.Message + "，请检查PLC连接情况后重启软件", 2);
                    break;
                }

            }
        }
        #endregion

        #region 加载工艺标准参数


        /// <summary>
        /// 加载工艺标准参数
        /// </summary>
        private void LoadAllStandardData()
        {
            try
            {
                standardDatas = new List<StandardData>();
                for (int i = 0; i < standardList.Count; i++)
                {
                    if (standardSavingManager.LoadStandardFile(standardPath, standardList[i], out StandardData standardData))
                    {
                        standardDatas.Add(standardData);
                    }
                    else
                    {
                        MessageBox.Show("加载标准文件异常。");
                        return;
                    }
                }
                dgv_StandardData.DataSource = new List<StandardData>(standardDatas);
                if (standardDatas.Count > 0)
                {
                    dgv_StandardData.FirstDisplayedScrollingRowIndex = dgv_StandardData.RowCount - 1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载标准数据异常：" + ex.Message);
            }
        }

        #endregion

        #region 转换配置参数函数
        /// <summary>
        /// 转换配置参数
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        private string GetSetting(string str)
        {
            try
            {
                foreach (var item in settingControl1.iniDatas)
                {
                    if (str == item.name)
                    {
                        return item.str;
                    }
                }
                return "";
            }
            catch (Exception ex)
            {
                log.AutoAddlog("转换配置参数数据异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
                return "";
            }
        }
        #endregion

        #region 按钮和事件
        private void btn_StartRun_Click(object sender, EventArgs e)
        {
            StartRun();
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            btn_StartRun.Enabled = true;
            AutoFlag = false;
            gb_Show.Enabled = true;
            log.AutoAddlog("软件自动运行已暂停！", 0);
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要关闭应用吗？", "关闭确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CloseAll();
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("确定要关闭应用吗？", "关闭确认", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CloseAll();
            }
            else
            {
                e.Cancel = true;
            }
        }
        /// <summary>
        /// 手动自放电触发事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txt_CellCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ManualRun();
            }
        }


        /// <summary>
        /// 增加标准
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_AddStandard_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txt_AddStandardName.Text.Trim();

                #region 输入条件
                if (name.Length < 1)
                {
                    MessageBox.Show("请先输入标准名!");
                    return;
                }
                if (!Regex.IsMatch(txt_AddStandardMinValue.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("标准值必须为数字");
                    return;
                }
                if (!Regex.IsMatch(txt_AddStandardMaxValue.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("标准值必须为数字");
                    return;
                }
                if (Convert.ToDouble(txt_AddStandardMaxValue.Text) <= Convert.ToDouble(txt_AddStandardMinValue.Text))
                {
                    MessageBox.Show("自放电时间：最大值不能小于等于最小值！");
                    return;
                }
                if (!Regex.IsMatch(txt_AddSelfDischargeMinTime.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("自放电时间必须为数字");
                    return;
                }
                if (!Regex.IsMatch(txt_AddSelfDischargeMaxTime.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("自放电时间必须为数字");
                    return;
                }
                if (Convert.ToDouble(txt_AddSelfDischargeMaxTime.Text) <= Convert.ToDouble(txt_AddSelfDischargeMinTime.Text))
                {
                    MessageBox.Show("自放电时间：最大值不能小于等于最小值！");
                    return;
                }
                #endregion

                if (standardList.Contains(name))
                {
                    MessageBox.Show("该标准名称已存在!");
                    return;
                }
                else
                {
                    //刷新列表
                    standardList.Add(name);
                    cbb_SelectStandardName.DataSource = new List<string>(standardList);
                }
                StandardData standardData = new StandardData()
                {
                    standardName = txt_AddStandardName.Text,
                    standardMinValue = txt_AddStandardMinValue.Text,
                    standardMaxValue = txt_AddStandardMaxValue.Text,
                    selfDischargeMinTime = txt_AddSelfDischargeMinTime.Text,
                    selfDischargeMaxTime = txt_AddSelfDischargeMaxTime.Text
                };
                standardDatas.Add(standardData);
                dgv_StandardData.DataSource = new List<StandardData>(standardDatas);
                if (standardDatas.Count > 0)
                {
                    dgv_StandardData.FirstDisplayedScrollingRowIndex = dgv_StandardData.RowCount - 1;
                }
                if (!standardSavingManager.SaveStandardFile(standardPath, txt_AddStandardName.Text, standardData))
                {
                    MessageBox.Show("保存标准失败。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存标准异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 修改标准
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_ChangeStandard_Click(object sender, EventArgs e)
        {
            try
            {
                string name = cbb_SelectStandardName.Text.Trim();

                #region 输入条件
                if (!Regex.IsMatch(txt_SelectStandardMinValue.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("标准值最小值必须为数字");
                    return;
                }
                if (!Regex.IsMatch(txt_SelectStandardMaxValue.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("标准值最大值必须为数字");
                    return;
                }
                if (Convert.ToDouble(txt_SelectStandardMaxValue.Text) <= Convert.ToDouble(txt_SelectStandardMinValue.Text))
                {
                    MessageBox.Show("自放电时间：最大值不能小于等于最小值！");
                    return;
                }
                if (!Regex.IsMatch(txt_SelectSelfDischargeMinTime.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("自放电时间必须为数字");
                    return;
                }
                if (!Regex.IsMatch(txt_SelectSelfDischargeMaxTime.Text, @"^[+-]?\d[.]?\d*$"))
                {
                    MessageBox.Show("自放电时间必须为数字");
                    return;
                }
                if (Convert.ToDouble(txt_SelectSelfDischargeMaxTime.Text) <= Convert.ToDouble(txt_SelectSelfDischargeMinTime.Text))
                {
                    MessageBox.Show("自放电时间：最大值不能小于等于最小值！");
                    return;
                }
                #endregion

                StandardData standardData = new StandardData()
                {
                    standardName = cbb_SelectStandardName.Text,
                    standardMinValue = txt_SelectStandardMinValue.Text,
                    standardMaxValue = txt_SelectStandardMaxValue.Text,
                    selfDischargeMinTime = txt_SelectSelfDischargeMinTime.Text,
                    selfDischargeMaxTime = txt_SelectSelfDischargeMaxTime.Text
                };
                standardDatas.Add(standardData);

                if (!standardSavingManager.SaveStandardFile(standardPath, name, standardData))
                {
                    MessageBox.Show("修改标准失败。");
                }
                else
                {
                    LoadAllStandardData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("修改标准异常：" + ex.Message);
            }
        }

        /// <summary>
        /// 删除标准
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_DeleteStandard_Click(object sender, EventArgs e)
        {
            try
            {
                string name = cbb_SelectStandardName.Text.Trim();
                if (standardSavingManager.DeleteStandardFile(standardPath, name))
                {
                    standardList.Remove(name);
                    cbb_SelectStandardName.DataSource = new List<string>(standardList);
                    LoadAllStandardData();
                }
                else
                {
                    MessageBox.Show("删除标准失败。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("删除标准异常：" + ex.Message);
            }
        }

        /// <summary>
        /// OCVValue选择值发生改变时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbb_OCVValue_SelectionChangeCommitted(object sender, EventArgs e)
        {
            iniConfigManager.SaveSetting("gb_Formula", "OCVValue", cbb_OCVValue.Text);
        }

        /// <summary>
        /// OCVTime选择值发生改变时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cbb_OCVTime_SelectionChangeCommitted(object sender, EventArgs e)
        {
            iniConfigManager.SaveSetting("gb_Formula", "OCVTime", cbb_OCVTime.Text);
        }

        private void btn_VTimeQuery_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                QueryVSqlData();
            }));
            btn_VExportData.Enabled = true;
        }

        private void btn_VCodeQuery_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                QueryVData();
            }));
            btn_VExportData.Enabled = true;
        }

        private void btn_VSelectPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.ShowDialog();
            if (folderBrowserDialog.SelectedPath != "")
            {
                txt_VPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btn_VExportData_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                DataGridView dataGridView = (DataGridView)dgv_VQueryData;
                string exportResult = exportData.ExportDataGridView(dataGridView, txt_VPath.Text);
                log.VAddlog(exportResult, 1);
            }));
            btn_VExportData.Enabled = false;
        }

        private void btn_TimeQuery_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                QueryHVSqlData();
            }));
            btn_ExportData.Enabled = true;
        }

        private void btn_CodeQuery_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                QuerySqlData();
            }));
            btn_ExportData.Enabled = true;
        }

        private void btn_SelectPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            folderBrowserDialog.ShowDialog();
            if (folderBrowserDialog.SelectedPath != "")
            {
                txt_Path.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btn_ExportData_Click(object sender, EventArgs e)
        {
            Task.Run(new Action(() =>
            {
                DataGridView dataGridView = (DataGridView)dgv_QueryData;
                string exportResult = exportData.ExportDataGridView(dataGridView, txt_Path.Text);
                log.QueryAddlog(exportResult, 0);
            }));
            btn_ExportData.Enabled = false;
        }


        private void tbPage_Setting_MouseClick(object sender, MouseEventArgs e)
        {
            if (LoginManager.CurrentUser.Authority < Authority.Administrator)
            {
                //设备设置ToolStripMenuItem.Enabled = false;
                LoginManager.ShowForm();
            }
            LoginManager.Instance.UserLogined += Instance_UserLogin;
            LoginManager.Instance.UserLogouted += Instance_UserLogout;
        }

        private void Instance_UserLogout(object sender, LoginEventArgs e)
        {
            // 登出成功
            SetTabPageEditable(tbPage_Setting, false);
            log.AutoAddlog($"用户({LoginManager.CurrentUser.UserName})登出成功", 1);
        }

        private void Instance_UserLogin(object sender, LoginEventArgs e)
        {
            // 登录成功
            SetTabPageEditable(tbPage_Setting, true);
            log.AutoAddlog($"用户({LoginManager.CurrentUser.UserName})登录成功", 1);
        }
        #endregion

        #region 关闭软件
        /// <summary>
        /// 关闭软件
        /// </summary>
        private void CloseAll()
        {
            cts?.Cancel();
            //极芯组合PLC
            PlcManager.Plcs["欧姆龙PLC1"].DisConnect();
            scannerManager[scannerName[0]].CloseScanner();
            scannerManager[scannerName[1]].CloseScanner();
            Process.GetCurrentProcess().Kill();
            Dispose();
        }

        #endregion

        #region 手动自放电测试
        //05FCE42ANAAALKC2E0003687

        /// <summary>
        /// 手动自放电测试
        /// </summary>
        private void ManualRun()
        {
            try
            {
                this.txt_CellCode.ImeMode = System.Windows.Forms.ImeMode.Disable;
                if (txt_CellCode.TextLength > 10
                    && txt_CellCode.TextLength < 25)
                {
                    btn_Result.Text = "";

                    #region 获取MES接口数据
                    string code = txt_CellCode.Text.Trim();
                    List<string> vs = new List<string>();
                    vs.Add(code);
                    string type = "C";
                    if (code.Length > 10 && code.Length < 17)
                    {
                        type = "G";
                    }
                    else
                    {
                        type = "C";
                    }
                    mesManager.GetGrade(vs, type, out SaveSqlData saveSqlData, out string strMes);
                    //获取MES接口数据
                    //Invoke(new Action(() =>
                    //{
                    //    txt_Mes.AppendText(Environment.NewLine);
                    //    string str = DateTime.Now.ToString("yyyyMMdd HH:mm:ss");
                    //    txt_Mes.AppendText(str + "***************************************************************************************************************************************************************************" + Environment.NewLine);
                    //    txt_Mes.AppendText(strMes + Environment.NewLine);
                    //}));

                    //工艺参数选择
                    bool receive = FormulaSelect(saveSqlData, cbb_OCVValue.Text, cbb_OCVTime.Text, out string ocvValue, out string ocvTime);
                    if (receive)
                    {
                        if (saveSqlData.flag == "True" && saveSqlData.IsOk == "OK")
                        {
                            if (ocvValue != "" || ocvTime != "")
                            {
                                #region 获取内阻数据
                                if (bT3562Manager.Measure(out decimal V, out decimal R))
                                {
                                    decimal volt = Math.Abs(V);
                                    decimal resistance = Math.Abs(R);
                                    txtBox_V.Text = volt.ToString();
                                    txtBox_R.Text = resistance.ToString();
                                    saveSqlData.V = volt.ToString();
                                    saveSqlData.R = resistance.ToString();
                                    //resultflag
                                    bool resultFlag = true;
                                    bool resultRVFlag = true;

                                    #region 判断OCIR，容量，批次，档位
                                    if (Convert.ToDecimal(saveSqlData.dcirValue) < Convert.ToDecimal(txt_OCIRMin.Text) || Convert.ToDecimal(saveSqlData.dcirValue) > Convert.ToDecimal(txt_OCIRMax.Text))
                                    {
                                        resultFlag = false;
                                        log.ManualAddlog($"DCIR数据不在设定范围内！当前值为：{saveSqlData.dcirValue}", 1);
                                    }
                                    if (Convert.ToDecimal(saveSqlData.capcityValue) < Convert.ToDecimal(txt_CapcityMin.Text) || Convert.ToDecimal(saveSqlData.capcityValue) > Convert.ToDecimal(txt_CapcityMax.Text))
                                    {
                                        resultFlag = false;
                                        log.ManualAddlog($"容量数据不在设定范围内！当前值为：{saveSqlData.capcityValue}", 1);
                                    }
                                    if (Convert.ToDecimal(saveSqlData.cellBatchCode) < Convert.ToDecimal(txt_cellBatchCodeMin.Text) || Convert.ToDecimal(saveSqlData.cellBatchCode) > Convert.ToDecimal(txt_cellBatchCodeMax.Text))
                                    {
                                        resultFlag = false;
                                        log.ManualAddlog($"批次不在设定范围内！当前值为：{saveSqlData.cellBatchCode}", 1);
                                    }
                                    if (saveSqlData.gradeCode != txt_GradeCode.Text)
                                    {
                                        resultFlag = false;
                                        log.ManualAddlog($"档位不在设定范围内！当前值为：{saveSqlData.gradeCode}", 1);
                                    }
                                    #endregion

                                    #region 判断ACIR结果
                                    if (volt < Convert.ToDecimal(txt_VMinShow.Text) || volt > Convert.ToDecimal(txt_VMaxShow.Text))
                                    {
                                        resultRVFlag = false;
                                        log.ManualAddlog($"电压不在设定范围内！", 1);
                                    }
                                    if (resistance < Convert.ToDecimal(txt_RMinShow.Text) || resistance > Convert.ToDecimal(txt_RMaxShow.Text))
                                    {
                                        resultRVFlag = false;
                                        log.ManualAddlog($"电阻不在设定范围内！", 1);
                                    }
                                    if (resultRVFlag)
                                    {
                                        saveSqlData.RVResult = "OK";
                                    }
                                    else
                                    {
                                        saveSqlData.RVResult = "NG";
                                    }

                                    if (resultFlag && resultRVFlag)
                                    {
                                        #region 计算自放电并显示
                                        double selfDisChargeTime = (DateTime.Now - Convert.ToDateTime(ocvTime)).TotalDays;
                                        saveSqlData.selfDischargeTime = selfDisChargeTime.ToString();
                                        //计算自放电
                                        decimal selfDisChargeValue = ((Convert.ToDecimal(ocvValue) - volt) * 1000) / ((decimal)selfDisChargeTime * 24);
                                        saveSqlData.selfDischargeValue = selfDisChargeValue.ToString();
                                        if (standardDatas.Count != 0)
                                        {
                                            decimal timeTest = Math.Round((decimal)selfDisChargeTime);
                                            for (int i = 0; i < standardDatas.Count; i++)
                                            {
                                                if (timeTest > Convert.ToDecimal(standardDatas[i].selfDischargeMinTime) && timeTest <= Convert.ToDecimal(standardDatas[i].selfDischargeMaxTime))
                                                {
                                                    if (Convert.ToDecimal(selfDisChargeValue) <= Convert.ToDecimal(standardDatas[i].standardMaxValue) && Convert.ToDecimal(selfDisChargeValue) >= Convert.ToDecimal(standardDatas[i].standardMinValue))
                                                    {
                                                        btn_Result.Text = "OK";
                                                        btn_Result.BackColor = Color.GreenYellow;
                                                        saveSqlData.selfDischargeResult = "OK";
                                                    }
                                                    else
                                                    {
                                                        btn_Result.Text = "NG";
                                                        btn_Result.BackColor = Color.Red;
                                                        saveSqlData.selfDischargeResult = "NG";
                                                        log.ManualAddlog($"自放电不符合工艺标准！当前值为：{selfDisChargeValue.ToString()}，范围：{standardDatas[i].standardMinValue} — {standardDatas[i].standardMaxValue}", 1);
                                                    }
                                                    saveSqlDatasManualShow.Add(saveSqlData);
                                                    //界面显示
                                                    Invoke(new Action(() =>
                                                    {
                                                        //表格超限删除
                                                        if (dgv_ManualData.RowCount == 100)
                                                        {
                                                            saveSqlDatasManualShow.RemoveRange(0, 50);
                                                        }
                                                        dgv_ManualData.DataSource = new List<SaveSqlData>(saveSqlDatasManualShow);
                                                        if (saveSqlDatasManualShow.Count > 0)
                                                        {
                                                            dgv_ManualData.FirstDisplayedScrollingRowIndex = dgv_ManualData.RowCount - 1;
                                                        }
                                                        if (!codeDataManager.BatchInsertCache(GetSetting("数据库数据表"), saveSqlData))
                                                        {
                                                            log.QueryAddlog("数据插入失败。", 2);
                                                        }
                                                    }));
                                                    return;
                                                }
                                                if (i == standardDatas.Count - 1)
                                                {
                                                    log.ManualAddlog($"未找到合适工艺标准！", 1);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            log.ManualAddlog($"工艺标准为空，请设定工艺标准！", 1);
                                        }
                                        #endregion
                                    }
                                    else
                                    {
                                        btn_Result.Text = "NG";
                                        btn_Result.BackColor = Color.Red;
                                        saveSqlData.selfDischargeResult = "null";
                                        saveSqlData.selfDischargeValue = "null";
                                        saveSqlData.selfDischargeTime = "null";
                                    }
                                    #endregion
                                }
                                else
                                {
                                    log.ManualAddlog($"电阻测量失败。", 2);
                                }
                                #endregion
                            }
                            else
                            {
                                log.ManualAddlog($"获取MES{cbb_OCVValue.Text}或{cbb_OCVTime.Text}为空！未测内阻", 2);
                            }
                        }
                        else
                        {
                            saveSqlData.V = "null";
                            saveSqlData.R = "null";
                            saveSqlData.RVResult = "null";
                            saveSqlData.selfDischargeValue = "null";
                            saveSqlData.selfDischargeTime = "null";
                            saveSqlData.selfDischargeResult = "null";
                            log.ManualAddlog($"未测电阻！MES返回数据为False！原因：{saveSqlData.returnMsg}", 1);
                        }
                    }
                    else
                    {
                        log.ManualAddlog($"获取MES{cbb_OCVValue.Text}或{cbb_OCVTime.Text}异常。", 2);
                    }

                    saveSqlDatasManualShow.Add(saveSqlData);
                    //界面显示
                    Invoke(new Action(() =>
                    {
                        //表格超限删除
                        if (dgv_ManualData.RowCount == 100)
                        {
                            saveSqlDatasManualShow.RemoveRange(0, 50);
                        }
                        dgv_ManualData.DataSource = new List<SaveSqlData>(saveSqlDatasManualShow);
                        if (saveSqlDatasManualShow.Count > 0)
                        {
                            dgv_ManualData.FirstDisplayedScrollingRowIndex = dgv_ManualData.RowCount - 1;
                        }
                        //插入数据
                        if (!codeDataManager.BatchInsertCache("123", saveSqlData))
                        {
                            log.QueryAddlog("数据插入失败。", 2);
                        }
                    }));
                }
                #endregion

                else
                {
                    log.ManualAddlog("条码长度不符合范围，目前长度为：" + txt_CellCode.TextLength, 1);
                }
            }
            catch (Exception ex)
            {
                log.ManualAddlog("手动测自放电运行异常，" + ex.Message, 2);
            }
            finally
            {
                Invoke(new Action(() =>
                {
                    txt_CellCode.Text = "";
                }));
            }
        }
        #endregion

        #region 工艺参数选择
        /// <summary>
        /// 工艺参数选择
        /// </summary>
        /// <param name="saveSqlData"></param>
        /// <param name="OCVValue"></param>
        /// <param name="OCVTime"></param>
        /// <param name="ocvValue"></param>
        /// <param name="ocvTime"></param>
        /// <returns></returns>
        private bool FormulaSelect(SaveSqlData saveSqlData, string OCVValue, string OCVTime, out string ocvValue, out string ocvTime)
        {
            ocvValue = "";
            ocvTime = "";
            try
            {

                switch (OCVValue)
                {
                    case "OCV1Value":
                        ocvValue = saveSqlData.ocv1Value;
                        break;
                    case "OCV2Value":
                        ocvValue = saveSqlData.ocv2Value;
                        break;
                    case "OCV3Value":
                        ocvValue = saveSqlData.ocv3Value;
                        break;
                    default:
                        break;
                }

                switch (OCVTime)
                {
                    case "OCV1Time":
                        ocvTime = saveSqlData.ocv1Time;
                        break;
                    case "OCV2Time":
                        ocvTime = saveSqlData.ocv2Time;
                        break;
                    case "OCV3Time":
                        ocvTime = saveSqlData.ocv3Time;
                        break;
                    default:
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                log.AutoAddlog("工艺参数选择异常：" + ex.Message, 2);
                return false;
            }
        }
        #endregion

        #region 开启自动运行线程
        /// <summary>
        /// 开启自动运行线程
        /// </summary>
        private void StartRun()
        {
            try
            {
                if (CheckInitialConditions())
                {
                    AutoFlag = true;
                    cts = new CancellationTokenSource();
                    Task.Run(new Action(() =>
                    {
                        Run(cts.Token, GetSetting("扫码触发地址"), Convert.ToInt16(GetSetting("扫码触发值")), GetSetting("扫码反馈地址"), Convert.ToInt16(GetSetting("扫码反馈OK")),
                        Convert.ToInt16(GetSetting("扫码反馈NG")), GetSetting("测厚存放地址"), GetSetting("数据库数据表"));
                        log.AutoAddlog($"自动运行已开启!", 0);
                        gb_Show.Enabled = false;
                        btn_StartRun.Enabled = false;

                    }), cts.Token);
                }
            }
            catch (Exception ex)
            {
                log.AutoAddlog("开启线程失败：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }
        #endregion

        #region 自动运行方法

        // 成员字段定义（Run 方法中提取出来的参数）
        private string OCVValue = "";
        private string OCVTime = "";
        private string GradeCode = "";

        private decimal OCIRMin = 0;
        private decimal OCIRMax = 0;
        private decimal CapcityMin = 0;
        private decimal CapcityMax = 0;
        private decimal cellBatchCodeMin = 0;
        private decimal cellBatchCodeMax = 0;
        private decimal VMin = 0;
        private decimal VMax = 0;
        private decimal RMin = 0;
        private decimal RMax = 0;
        private decimal maxD = 0;

        /// <summary>
        /// 自动运行流程
        /// </summary>
        /// <param name="token"></param>
        /// <param name="startScan"></param>
        /// <param name="startScanValue"></param>
        /// <param name="endScan"></param>
        /// <param name="resultOK"></param>
        /// <param name="resultNG"></param>
        /// <param name="sqlTableName"></param>
        private void Run(CancellationToken token, string startScan, short startScanValue, string endScan, short resultOK, short resultNG, string thicknessAdr, string sqlTableName)
        {
            short temp = 0;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    //读取PLC触发信号
                    if (PlcManager.Plcs["欧姆龙PLC1"].Read(startScan, out short result))
                    {
                        if (IsRisingEdge(temp, result, startScanValue))
                        {
                            LoadParametersFromUI();
                            short toPlcResult = HandleTriggerSignal(endScan, resultOK, resultNG, thicknessAdr, sqlTableName);
                            WritePlcResult(endScan, toPlcResult);
                        }
                        temp = result;
                    }
                    else
                    {
                        AutoFlag = false;
                        PLCFlag = false;
                        log.AutoAddlog($"读取PLC点位{startScan}数据异常，自动运行已关闭！", 2);
                    }
                }
                catch (Exception ex)
                {
                    log.AutoAddlog("自动运行异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
                }
            }
        }

        /// <summary>
        /// 检查初始化信号
        /// </summary>
        /// <returns></returns>
        private bool CheckInitialConditions()
        {
            if (!AutoFlag) return LogAndStop("自动运行已停止！", 2);
            if (!PLCFlag) return LogAndStop("PLC连接失败，已停止运行！请检查PLC连接情况！", 2);
            if (!scannerManager[scannerName[0]].IsOpen) return LogAndStop("扫码器1连接失败，自动运行已停止运行！请检查扫码器连接情况！", 2);
            if (!scannerManager[scannerName[1]].IsOpen) return LogAndStop("扫码器2连接失败，自动运行已停止运行！请检查扫码器连接情况！", 2);
            if (!bT3562AFlag) return LogAndStop("内阻仪连接失败，已停止运行！请检查内阻仪连接情况！", 2);
            return true;
        }

        /// <summary>
        /// 方法停止并日志记录
        /// </summary>
        /// <param name="message"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        private bool LogAndStop(string message, int level)
        {
            log.AutoAddlog(message, level);
            AutoFlag = false;
            return false;
        }

        /// <summary>
        /// 加载UI参数数据，给予后续使用
        /// </summary>
        private void LoadParametersFromUI()
        {
            Invoke(new Action(() =>
            {
                maxD = Convert.ToDecimal(txt_cellBatchCodeMaxMain.Text);
                OCVValue = cbb_OCVValue.Text;
                OCVTime = cbb_OCVTime.Text;
                OCIRMin = Convert.ToDecimal(txt_OCIRMinMain.Text);
                OCIRMax = Convert.ToDecimal(txt_OCIRMaxMain.Text);
                CapcityMin = Convert.ToDecimal(txt_CapcityMinMain.Text);
                CapcityMax = Convert.ToDecimal(txt_CapcityMaxMain.Text);
                cellBatchCodeMin = Convert.ToDecimal(txt_cellBatchCodeMinMain.Text);
                cellBatchCodeMax = Convert.ToDecimal(txt_cellBatchCodeMaxMain.Text);
                GradeCode = txt_GradeCodeMain.Text;
                VMin = Convert.ToDecimal(txt_VMinMain.Text);
                VMax = Convert.ToDecimal(txt_VMaxMain.Text);
                RMin = Convert.ToDecimal(txt_RMinMain.Text);
                RMax = Convert.ToDecimal(txt_RMaxMain.Text);
            }));
        }

        /// <summary>
        /// 判定触发信号上升沿
        /// </summary>
        /// <param name="previous"></param>
        /// <param name="current"></param>
        /// <param name="triggerValue"></param>
        /// <returns></returns>
        private bool IsRisingEdge(short previous, short current, short triggerValue)
        {
            return previous != current && current == triggerValue && current != -1 && previous != -1;
        }

        /// <summary>
        /// 处理PLC扫码触发信号
        /// </summary>
        /// <param name="result"></param>
        /// <param name="endScan"></param>
        /// <param name="resultOK"></param>
        /// <param name="resultNG"></param>
        /// <param name="sqlTableName"></param>
        private short HandleTriggerSignal(string endScan, short resultOK, short resultNG, string thicknessAdr, string sqlTableName)
        {
            short toPlcResult = 2;
            try
            {
                SaveSqlData saveSqlData;
                //在第一次判断若不通过，不执行后续方法
                if (!TryScanBarcodes(out saveSqlData, out string strCode))
                {
                    log.AutoAddlog("两个扫码器未同时扫码获取mes成功，排出电池", 1);
                    return toPlcResult;
                }

                if (!FormulaSelect(saveSqlData, OCVValue, OCVTime, out string ocvValue, out string ocvTime))
                {
                    log.AutoAddlog($"条码：{strCode}，获取MES工艺参数{OCVValue}或{OCVTime}异常。", 2);
                    return toPlcResult;
                }

                if (!(saveSqlData.flag == "True" && saveSqlData.IsOk == "OK"))
                {
                    log.AutoAddlog($"条码：{strCode}，MES返回数据为False！原因：{saveSqlData.returnMsg}", 1);
                    return toPlcResult;
                }

                if (string.IsNullOrEmpty(ocvValue) || string.IsNullOrEmpty(ocvTime))
                {
                    log.AutoAddlog($"条码：{strCode}，获取MES工艺参数为空！未测内阻", 2);
                    return toPlcResult;
                }

                if (!MeasureResistance(ref saveSqlData, strCode))
                {
                    return toPlcResult;
                }

                if (!MeasureThicknessData(ref saveSqlData, thicknessAdr))
                {
                    return toPlcResult;
                }
                toPlcResult = EvaluateAndSaveResult(saveSqlData, strCode, ocvValue, ocvTime, resultOK, resultNG, sqlTableName);
                return toPlcResult;
            }
            catch (Exception ex)
            {
                log.AutoAddlog("自动运行方法运行异常：" + ex.Message, 2);
                return toPlcResult;
            }
        }

        /// <summary>
        /// 扫码器获取条码
        /// </summary>
        /// <param name="saveSqlData"></param>
        /// <param name="strCode"></param>
        /// <returns></returns>
        private bool TryScanBarcodes(out SaveSqlData saveSqlData, out string strCode)
        {
            saveSqlData = null;
            strCode = string.Empty;

            SaveSqlData data1 = null, data2 = null;
            string code1 = "", code2 = "";

            var task1 = Task.Run(() => ScanRun(scannerName[0], out data1, out code1));
            var task2 = Task.Run(() => ScanRun(scannerName[1], out data2, out code2));

            Task.WaitAll(task1, task2);

            if (task1.Result == 1 && task2.Result == 1 && data1.cellBarCode == data2.cellBarCode)
            {
                saveSqlData = data1;
                strCode = code1;
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 电池测厚数据获取
        /// </summary>
        /// <param name="thicknessAdr"></param>
        /// <param name="thicknessData"></param>
        /// <returns></returns>
        private bool MeasureThicknessData(ref SaveSqlData data, string thicknessAdr)
        {
            if (!PlcManager.Plcs["欧姆龙PLC1"].Read(thicknessAdr, out short result))
            {
                log.AutoAddlog($"电池测厚数据读取失败。", 2);
                PLCFlag = false;
                return false;
            }

            string thicknessData = result.ToString();
            data.thicknessData = thicknessData;
            return true;
        }

        /// <summary>
        /// 内阻仪电压测量
        /// </summary>
        /// <param name="data"></param>
        /// <param name="code"></param>
        /// <param name="volt"></param>
        /// <param name="resistance"></param>
        /// <returns></returns>
        private bool MeasureResistance(ref SaveSqlData data, string code)
        {
            if (!bT3562Manager.Measure(out decimal volt, out decimal resistance))
            {
                data.V = "error";
                data.R = "error";
                data.RVResult = "null";
                data.selfDischargeValue = "null";
                data.selfDischargeTime = "null";
                data.selfDischargeResult = "null";
                log.AutoAddlog($"条码：{code}，电压电阻测量失败。", 2);
                return false;
            }

            // 用局部变量缓存值，避免捕获 out 变量
            decimal v = Math.Abs(volt);
            decimal r = Math.Abs(resistance);
            Invoke(new Action(() =>
            {
                txt_VMain.Text = v.ToString();
                txt_RMain.Text = r.ToString();
            }));
            data.V = volt.ToString();
            data.R = resistance.ToString();
            return true;
        }

        /// <summary>
        /// 写入PLC结果
        /// </summary>
        /// <param name="point"></param>
        /// <param name="value"></param>
        private void WritePlcResult(string point, short value)
        {
            if (!PlcManager.Plcs["欧姆龙PLC1"].Write(point, value))
            {
                AutoFlag = false;
                log.AutoAddlog($"写入PLC点位{point}异常，自动运行已关闭！", 2);
            }
            else
            {
                log.AutoAddlog($"写入PLC点位{point}值：{value}", value == 1 ? 0 : 1);
            }
        }

        /// <summary>
        /// 评估并保存检测结果，包括ACIR检查、自放电计算、UI更新和数据库插入等
        /// </summary>
        /// <param name="saveSqlData"></param>
        /// <param name="strCode"></param>
        /// <param name="ocvValue"></param>
        /// <param name="ocvTime"></param>
        /// <param name="volt"></param>
        /// <param name="resistance"></param>
        /// <param name="endScan"></param>
        /// <param name="resultOK"></param>
        /// <param name="resultNG"></param>
        /// <param name="sqlTableName"></param>
        private short EvaluateAndSaveResult(SaveSqlData saveSqlData, string strCode, string ocvValue, string ocvTime, short resultOK, short resultNG, string sqlTableName)
        {
            bool isMainPass = true;
            bool isRVPass = true;
            short toPlcResult = 2;

            // 判断 OCIR、容量、批次、档位
            if (!InRange(saveSqlData.dcirValue, OCIRMin, OCIRMax))
            {
                isMainPass = false;
                log.AutoAddlog($"条码：{strCode}，DCIR数据不在范围内！当前值：{saveSqlData.dcirValue}", 1);
            }

            if (!InRange(saveSqlData.capcityValue, CapcityMin, CapcityMax))
            {
                isMainPass = false;
                log.AutoAddlog($"条码：{strCode}，容量数据不在范围内！当前值：{saveSqlData.capcityValue}", 1);
            }

            if ((DateTime.Now - Convert.ToDateTime(saveSqlData.ocv2Time)).TotalDays - 1 > (double)maxD)
            {
                isMainPass = false;
                log.AutoAddlog($"条码：{strCode}，批次时间超限，时间为：{saveSqlData.ocv2Time}", 1);
            }

            if (saveSqlData.gradeCode != GradeCode)
            {
                isMainPass = false;
                log.AutoAddlog($"条码：{strCode}，档位不匹配，当前值为：{saveSqlData.gradeCode}", 1);
            }

            // 判断电压/电阻是否合格
            if (!InRange(saveSqlData.V, VMin, VMax))
            {
                isRVPass = false;
                log.AutoAddlog($"条码：{strCode}，电压不在范围内！", 1);
            }

            if (!InRange(saveSqlData.R, RMin, RMax))
            {
                isRVPass = false;
                log.AutoAddlog($"条码：{strCode}，电阻不在范围内！", 1);
            }

            saveSqlData.RVResult = isRVPass ? "OK" : "NG";

            // 计算自放电并判断工艺标准
            if (isMainPass && isRVPass)
            {
                // 计算自放电时间（天）
                double selfDisChargeTime = (DateTime.Now - Convert.ToDateTime(ocvTime)).TotalDays;
                saveSqlData.selfDischargeTime = selfDisChargeTime.ToString();
                // 计算自放电值 (避免除以0)
                decimal selfDisChargeValue = 0;
                if (selfDisChargeTime > 0)
                {
                    selfDisChargeValue = ((Convert.ToDecimal(ocvValue) - (Convert.ToDecimal(saveSqlData.V))) * 1000) / ((decimal)selfDisChargeTime * 24);
                }
                saveSqlData.selfDischargeValue = selfDisChargeValue.ToString();

                // 如果存在工艺标准
                if (standardDatas.Count != 0)
                {
                    decimal timeTest = Math.Round((decimal)selfDisChargeTime);
                    bool standardFound = false;
                    for (int i = 0; i < standardDatas.Count; i++)
                    {
                        decimal stdMinTime = Convert.ToDecimal(standardDatas[i].selfDischargeMinTime);
                        decimal stdMaxTime = Convert.ToDecimal(standardDatas[i].selfDischargeMaxTime);
                        // 找到对应时间段的标准
                        if (timeTest > stdMinTime && timeTest <= stdMaxTime)
                        {
                            standardFound = true;
                            decimal stdMinValue = Convert.ToDecimal(standardDatas[i].standardMinValue);
                            decimal stdMaxValue = Convert.ToDecimal(standardDatas[i].standardMaxValue);
                            // 更新UI并记录判断结果
                            Invoke(new Action(() =>
                            {
                                if (Convert.ToDecimal(selfDisChargeValue) >= stdMinValue && Convert.ToDecimal(selfDisChargeValue) <= stdMaxValue)
                                {
                                    btn_ResultMain.Text = "OK";
                                    btn_ResultMain.BackColor = Color.GreenYellow;
                                    saveSqlData.selfDischargeResult = "OK";
                                }
                                else
                                {
                                    btn_ResultMain.Text = "NG";
                                    btn_ResultMain.BackColor = Color.Red;
                                    saveSqlData.selfDischargeResult = "NG";
                                    log.AutoAddlog($"条码：{strCode}，自放电不符合工艺标准！当前值为：{selfDisChargeValue}，范围：{stdMinValue} — {stdMaxValue}", 1);
                                    isMainPass = false;
                                }
                                // 添加到主界面数据显示列表并刷新表格
                                saveSqlDatasMainShow.Add(saveSqlData);
                                if (dgv_DataInfo.RowCount == 100)
                                {
                                    saveSqlDatasMainShow.RemoveRange(0, 50);
                                }
                                dgv_DataInfo.DataSource = new List<SaveSqlData>(saveSqlDatasMainShow);
                                if (saveSqlDatasMainShow.Count > 0)
                                {
                                    dgv_DataInfo.FirstDisplayedScrollingRowIndex = dgv_DataInfo.RowCount - 1;
                                }
                            }));
                            // 如果判定为不合格，写入PLC NG并退出循环
                            if (saveSqlData.selfDischargeResult != "OK")
                            {
                                log.AutoAddlog($"条码：{strCode}，自放电结果反馈失败", 2);
                                //if (PlcManager.Plcs["欧姆龙PLC1"].Write(endScan, resultNG))
                                //{
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}值：{resultNG}", 1);
                                //}
                                //else
                                //{
                                //    AutoFlag = false;
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}异常，自动运行已关闭！", 2);
                                //}
                                //break;
                            }
                            // 插入数据库并写入PLC
                            if (codeDataManager.BatchInsertCache(sqlTableName, saveSqlData))
                            {
                                sqlFlag = true;
                                toPlcResult = resultOK;
                                //if (PlcManager.Plcs["欧姆龙PLC1"].Write(endScan, resultOK))
                                //{
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}值：{resultOK}", 0);
                                //}
                                //else
                                //{
                                //    AutoFlag = false;
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}异常，自动运行已关闭！", 2);
                                //}
                            }
                            else
                            {
                                sqlFlag = false;
                                log.AutoAddlog($"条码：{strCode}，数据插入失败", 2);
                                //if (PlcManager.Plcs["欧姆龙PLC1"].Write(endScan, resultNG))
                                //{
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}值：{resultNG}", 1);
                                //}
                                //else
                                //{
                                //    AutoFlag = false;
                                //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}异常，自动运行已关闭！", 2);
                                //}
                            }
                            break;
                        }
                        // 如果最后一个标准也未匹配，记录日志并写入PLC NG
                        if (i == standardDatas.Count - 1 && !standardFound)
                        {
                            log.AutoAddlog($"条码：{strCode}，未找到合适工艺标准！", 1);
                            //if (PlcManager.Plcs["欧姆龙PLC1"].Write(endScan, resultNG))
                            //{
                            //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}值：{resultNG}", 1);
                            //}
                            //else
                            //{
                            //    AutoFlag = false;
                            //    log.AutoAddlog($"条码：{strCode}，写入PLC点位{endScan}异常，自动运行已关闭！", 2);
                            //}
                            break;
                        }
                    }
                }
                else
                {
                    // 工艺标准为空，设置相关字段并记录日志
                    saveSqlData.V = "null";
                    saveSqlData.R = "null";
                    saveSqlData.RVResult = "null";
                    saveSqlData.selfDischargeValue = "null";
                    saveSqlData.selfDischargeTime = "null";
                    saveSqlData.selfDischargeResult = "工艺标准为空";
                    log.AutoAddlog($"条码：{strCode}，工艺标准为空，请设定工艺标准！", 1);
                    isMainPass = false;
                }
            }
            else
            {
                // ACIR不合格处理：更新UI显示为NG
                Invoke(new Action(() =>
                {
                    btn_ResultMain.Text = "NG";
                    btn_ResultMain.BackColor = Color.Red;
                    saveSqlData.selfDischargeResult = "null";
                    saveSqlData.selfDischargeValue = "null";
                    saveSqlData.selfDischargeTime = "null";
                }));
            }

            // 添加到主界面数据显示列表并刷新表格，插入数据库
            saveSqlDatasMainShow.Add(saveSqlData);
            Invoke(new Action(() =>
            {
                if (dgv_DataInfo.RowCount == 100)
                {
                    saveSqlDatasMainShow.RemoveRange(0, 50);
                }
                dgv_DataInfo.DataSource = new List<SaveSqlData>(saveSqlDatasMainShow);
                if (saveSqlDatasMainShow.Count > 0)
                {
                    dgv_DataInfo.FirstDisplayedScrollingRowIndex = dgv_DataInfo.RowCount - 1;
                }
                // 插入数据库
                if (codeDataManager.BatchInsertCache(sqlTableName, saveSqlData))
                {
                    sqlFlag = true;
                }
                else
                {
                    sqlFlag = false;
                    log.AutoAddlog($"数据插入数据库表{sqlTableName}失败。", 2);
                }
            }));
            return toPlcResult;
        }

        /// <summary>
        /// 针对ocv值进行标准判定
        /// </summary>
        /// <param name="value"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        private bool InRange(object value, decimal min, decimal max)
        {
            if (value == null || !decimal.TryParse(value.ToString(), out decimal val))
                return false;
            return val >= min && val <= max;
        }

        #endregion

        #region 自动扫码方法
        /// <summary>
        /// 自动扫码方法
        /// </summary>
        /// <param name="id"></param>
        /// <param name="saveSqlData"></param>
        /// <param name="strCode"></param>
        /// <returns></returns>
        private int ScanRun(string id, out SaveSqlData saveSqlData, out string strCode)
        {
            saveSqlData = new SaveSqlData();
            string codeSelect = "C";
            strCode = "";
            try
            {
                string str = scannerManager[id].GetCode();
                if (str.Length > 10 && str.Length < 17)
                {
                    codeSelect = "G";
                }
                else
                {
                    codeSelect = "C";
                }
                Invoke(new Action(() =>
                {
                    if (id == scannerName[0])
                    {
                        txt_CodeScanner1.Text = str.ToString();
                    }
                    else
                    {
                        txt_CodeScanner2.Text = str.ToString();
                    }
                }));
                if (str != "ERROR")
                {
                    //获取MES接口数据
                    List<string> mesDataList = new List<string>();
                    mesDataList.Add(str);
                    //获取MES接口数据
                    string mesResult = mesManager.GetGrade(mesDataList, codeSelect, out SaveSqlData saveSqlDataTest, out string strMes);
                    log.AutoAddlog($"条码：{str}，请求MES信息：" + mesResult, 1);

                    //Invoke(new Action(() =>
                    //{
                    //    txt_Mes.AppendText(Environment.NewLine);
                    //    txt_Mes.AppendText(DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + " ***************************************************************************************************************************************************************************" + Environment.NewLine);
                    //    txt_Mes.AppendText(strMes + Environment.NewLine);
                    //}));

                    saveSqlData = saveSqlDataTest;
                    log.AutoAddlog($"扫码为：{str}，获取MES条码为：{saveSqlData.cellBarCode}", 0);
                    return 1;
                }
                else
                {
                    log.AutoAddlog($"扫码器扫不上码，返回：" + str + $"，请调试扫码器", 1);
                    return 2;
                }
            }
            catch (Exception ex)
            {
                log.AutoAddlog($"自动扫码异常：{ex.Message}", 2);
                return 2;
            }
        }
        #endregion

        #region 秒表心跳
        /// <summary>
        /// 秒表心跳
        /// </summary>
        private void Time()
        {
            int num = 0;
            while (true)
            {
                try
                {
                    if (num == 0)
                    {
                        num++;
                    }
                    if (num == 1)
                    {
                        num++;
                    }
                    else if (num == 2)
                    {
                        num = 1;
                    }
                    Invoke(new Action(() =>
                    {
                        tssl_TimeNow.Text = DateTime.Now.ToString("yyyyMMdd HH:mm:ss");
                    }));
                    //自动运行
                    if (!AutoFlag)
                    {
                        btn_AutoRun.BackColor = Color.Red;
                    }
                    else
                    {
                        if (num == 1)
                        {
                            btn_AutoRun.BackColor = Color.GreenYellow;
                        }
                        else if (num == 2)
                        {
                            btn_AutoRun.BackColor = Color.PeachPuff;
                        }
                    }
                    //扫码器
                    if (!scannerManager[scannerName[0]].IsOpen)
                    {
                        btn_ScannerConnnect.BackColor = Color.Red;
                    }
                    else
                    {
                        if (num == 1)
                        {
                            btn_ScannerConnnect.BackColor = Color.GreenYellow;
                        }
                        else if (num == 2)
                        {
                            btn_ScannerConnnect.BackColor = Color.PeachPuff;
                        }
                    }
                    //扫码器
                    if (!scannerManager[scannerName[1]].IsOpen)
                    {
                        btn_ScannerConnnect2.BackColor = Color.Red;
                    }
                    else
                    {
                        if (num == 1)
                        {
                            btn_ScannerConnnect2.BackColor = Color.GreenYellow;
                        }
                        else if (num == 2)
                        {
                            btn_ScannerConnnect2.BackColor = Color.PeachPuff;
                        }
                    }
                    //内阻仪
                    if (!bT3562AFlag)
                    {
                        btn_bT3562AConnnect.BackColor = Color.Red;
                    }
                    else
                    {
                        if (num == 1)
                        {
                            btn_bT3562AConnnect.BackColor = Color.GreenYellow;
                        }
                        else if (num == 2)
                        {
                            btn_bT3562AConnnect.BackColor = Color.PeachPuff;
                        }
                    }
                    //数据库
                    if (!sqlFlag)
                    {
                        btn_SQLConnnect.BackColor = Color.Red;
                    }
                    else
                    {
                        if (num == 1)
                        {
                            btn_SQLConnnect.BackColor = Color.GreenYellow;
                        }
                        else if (num == 2)
                        {
                            btn_SQLConnnect.BackColor = Color.PeachPuff;
                        }
                    }
                    Thread.Sleep(1000);
                }
                catch (Exception ex)
                {
                    log.ManualAddlog("秒表异常：" + ex.Message, 2);
                    log.AutoAddlog("秒表异常：" + ex.Message, 2);
                    Thread.Sleep(10000);
                }
            }
        }
        #endregion

        #region 临时范围显示
        private void txt_OCIRMin_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_OCIRMin.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("OCIR必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "OCIRMin", txt_OCIRMin.Text);
        }
        private void txt_OCIRMax_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_OCIRMax.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("OCIR必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "OCIRMax", txt_OCIRMax.Text);
        }
        private void txt_cellBatchCode_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_cellBatchCodeMax.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("批次必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "CellBatchCodeMax", txt_cellBatchCodeMax.Text);
        }
        private void txt_cellBatchCodeMin_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_cellBatchCodeMin.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("批次必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "CellBatchCodeMin", txt_cellBatchCodeMin.Text);
        }
        private void txt_GradeCode_TextChanged(object sender, EventArgs e)
        {
            iniConfigManager.SaveSetting("gb_TestShow", "GradeCode", txt_GradeCode.Text);
        }
        private void txt_CapcityMax_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_CapcityMax.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("容量必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "CapcityMax", txt_CapcityMax.Text);
        }
        private void txt_CapcityMin_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_CapcityMin.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("容量必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "CapcityMin", txt_CapcityMin.Text);
        }
        private void txt_VMinShow_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_VMinShow.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("电压必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "vMinShow", txt_VMinShow.Text);
        }
        private void txt_VMaxShow_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_VMaxShow.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("电压必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "vMaxhow", txt_VMaxShow.Text);
        }
        private void txt_RMinShow_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_RMinShow.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("电阻必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "rMinShow", txt_RMinShow.Text);
        }
        private void txt_RMaxShow_TextChanged(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(txt_RMaxShow.Text, @"^[+-]?\d[.]?\d*$"))
            {
                MessageBox.Show("电阻必须为数字");
                return;
            }
            iniConfigManager.SaveSetting("gb_TestShow", "rMaxShow", txt_RMaxShow.Text);
        }
        #endregion

        #region 根据时间查询数据库数据
        /// <summary>
        /// 根据时间查询数据库数据
        /// </summary>
        public void QueryHVSqlData()
        {
            try
            {
                Invoke(new Action(() =>
                {
                    if (codeDataManager.QueryDatas(txt_SqlHVDataTable.Text, txtBox_HVVariableParameter.Text, Convert.ToDateTime(dtp_HVStartTime.Value.ToString()), Convert.ToDateTime(dtp_HVStopTime.Value.ToString()), out saveSqlDatasQueryShow))
                    {
                        dgv_QueryData.DataSource = saveSqlDatasQueryShow;
                        log.QueryAddlog("数据查询成功,数量：" + saveSqlDatasQueryShow.Count, 0);
                    }
                    else
                    {
                        log.QueryAddlog("数据查询失败。", 2);
                    }
                }));
            }
            catch (Exception ex)
            {
                log.QueryAddlog("数据查询失败：" + ex.Message, 2);
            }

        }
        public void QueryVSqlData()
        {
            try
            {
                Invoke(new Action(() =>
                {
                    if (codeDataManager.QueryDatas(txt_SqlVDataTable.Text, txt_VVariableParameter.Text, Convert.ToDateTime(dtp_VStartTime.Value.ToString()), Convert.ToDateTime(dtp_VEndTime.Value.ToString()), out vQueryDatas))
                    {
                        dgv_VQueryData.DataSource = vQueryDatas;
                        log.VAddlog("数据查询成功,数量：" + vQueryDatas.Count, 0);
                    }
                    else
                    {
                        log.VAddlog("数据查询失败", 2);
                    }
                }));
            }
            catch (Exception ex)
            {
                log.VAddlog("数据查询失败：" + ex.Message, 2);
            }

        }
        #endregion

        #region 根据条码查询数据
        /// <summary>
        /// 根据条码查询数据
        /// </summary>
        public void QuerySqlData()
        {
            try
            {
                Invoke(new Action(() =>
                {
                    //查找数据
                    if (codeDataManager.QueryDatasFromCode(GetSetting("数据库数据表"), "cellBarCode", txt_QueryCode.Text, out saveSqlDatasQueryShow))
                    {
                        dgv_QueryData.DataSource = saveSqlDatasQueryShow;
                        log.QueryAddlog("数据查询成功,数量：" + saveSqlDatasQueryShow.Count, 0);
                    }
                    else
                    {
                        log.QueryAddlog("数据查询失败。", 2);
                        return;
                    }
                }));
            }
            catch (Exception ex)
            {
                log.QueryAddlog("数据查询失败：" + ex.Message, 2);
            }
        }

        public void QueryVData()
        {
            try
            {
                Invoke(new Action(() =>
                {
                    //查找数据
                    if (codeDataManager.QueryDatasFromCode(GetSetting("数据库数据表"), "cellBarCode", txt_VQueryCode.Text, out vQueryDatas))
                    {
                        dgv_VQueryData.DataSource = vQueryDatas;
                        log.VAddlog("数据查询成功,数量：" + vQueryDatas.Count, 0);
                    }
                    else
                    {
                        log.VAddlog("数据查询失败。", 2);
                        return;
                    }
                }));
            }
            catch (Exception ex)
            {
                log.VAddlog("数据查询失败：" + ex.Message, 2);
            }
        }
        #endregion

        #region 保存配置文件

        /// <summary>
        /// 保存配置参数
        /// </summary>
        /// <param name = "control" ></ param >
        public void SaveSetting(object control)
        {
            var groupBox = control as GroupBox;
            string gbName = groupBox.Text;
            foreach (var control2 in groupBox.Controls)
            {
                if (control2 is TextBox)
                {
                    var tmpTxt = control2 as TextBox;
                    iniConfigManager.SaveSetting(gbName, tmpTxt.Name, tmpTxt.Text);
                }
                if (control2 is CheckBox)
                {
                    var cb = control2 as CheckBox;
                    iniConfigManager.SaveSetting(gbName, cb.Name, cb.Checked ? "True" : "False");
                }
                if (control2 is ComboBox)
                {
                    var comBox = control2 as ComboBox;
                    iniConfigManager.SaveSetting(gbName, comBox.Name, comBox.Text);
                }
                if (control2 is GroupBox)
                {
                    SaveSetting(control2);
                }
            }
        }

        #endregion

        #region 配置文件加载

        /// <summary>
        /// 配置文件加载
        /// </summary>
        /// <param name="control"></param>
        public void LoadSetting(object control)
        {
            var groupBox = control as GroupBox;
            string gbName = groupBox.Text;
            foreach (var control2 in groupBox.Controls)
            {
                if (control2 is TextBox)
                {
                    var tmpTxt = control2 as TextBox;
                    tmpTxt.Text = iniConfigManager.LoadSetting(gbName, tmpTxt.Name, "");
                }
                if (control2 is CheckBox)
                {
                    var cb = control2 as CheckBox;
                    cb.Checked = iniConfigManager.LoadSetting(gbName, cb.Name, "False") == "True" ? true : false;
                }
                if (control2 is ComboBox)
                {
                    var comBox = control2 as ComboBox;
                    comBox.Text = iniConfigManager.LoadSetting(gbName, comBox.Name, "");
                }
                if (control2 is GroupBox)
                {
                    LoadSetting(control2);
                }
            }
        }

        #endregion

        #region 子控件绑定事件

        /// <summary>
        /// 控件绑定事件
        /// </summary>
        /// <param name="parent"></param>
        private void BindControlEvents(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox textBox)
                {
                    textBox.TextChanged += (s, e) => SaveTextbox(ctrl);
                }
                else if (ctrl is ComboBox comboBox)
                {
                    comboBox.SelectedIndexChanged += (s, e) => SaveComboBox(ctrl);
                }

                // 若控件还有子控件（例如 GroupBox、Panel 嵌套），递归绑定
                if (ctrl.HasChildren)
                {
                    BindControlEvents(ctrl);
                }
            }
        }

        /// <summary>
        /// 保存Textbox控件数据
        /// </summary>
        /// <param name="control"></param>
        public void SaveTextbox(object control)
        {
            var control2 = control as TextBox;
            string gbName = control2.Parent.Text;
            if (control2 is TextBox)
            {
                var tmpTxt = control2 as TextBox;
                iniConfigManager.SaveSetting(gbName, tmpTxt.Name, tmpTxt.Text);
            }

        }

        /// <summary>
        /// 保存ComboBox控件数据
        /// </summary>
        /// <param name="control"></param>
        public void SaveComboBox(object control)
        {
            var control2 = control as ComboBox;
            string gbName = control2.Parent.Text;
            if (control2 is ComboBox)
            {
                var tmpTxt = control2 as ComboBox;
                iniConfigManager.SaveSetting(gbName, tmpTxt.Name, tmpTxt.Text);
            }

        }

        #endregion
    }
}

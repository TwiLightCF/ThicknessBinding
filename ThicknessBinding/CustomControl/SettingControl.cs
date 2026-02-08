using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logging;
using Newtonsoft.Json;
using ThicknessBinding.BLL;

namespace ThicknessBinding.CustomControl
{
    public partial class SettingControl : UserControl
    {
        //配置参数集合
        public List<IniData> iniDatas = new List<IniData>();
        //配置参数保存地址
        private string iniPath = Environment.CurrentDirectory + @"\Setting.ini";
        LogManager log = new LogManager();

        public SettingControl()
        {
            iniDatas = new List<IniData>();  // ✅ 显式初始化
            InitializeComponent();
            if (DesignMode) return; // ✅ 保护设计器模式
            log = new LogManager(list_settingLog);
            Initial();
            InitDataGridViewData();
        }


        #region 初始化
        private void Initial()
        {
            try
            {
                #region 初始化dataGridView
                //dgv_SettingData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
                dgv_SettingData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgv_SettingData.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgv_SettingData.AutoGenerateColumns = false;
                dgv_SettingData.DataSource = iniDatas;

                #endregion

                #region 加载配置参数
                if (!File.Exists(iniPath))
                {
                    File.WriteAllText(iniPath, "");
                }
                string json = File.ReadAllText(iniPath);
                iniDatas = JsonConvert.DeserializeObject<List<IniData>>(json);
                if (iniDatas != null)
                {
                    dgv_SettingData.DataSource = new List<IniData>(iniDatas);
                }
                else
                {
                    log.SettingAddlog("配置参数为空！", 1);
                }
                //如果为空或者最下面无空行
                if (iniDatas != null)
                {
                    if (iniDatas.Count == 0 || !(dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[0].Value == null && dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[1].Value == null && dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[2].Value == null))
                    {
                        IniData iniData = new IniData();
                        iniData.delete = true;
                        iniDatas.Add(iniData);
                        AddDataGridView(dgv_SettingData, iniDatas);
                    }
                    else
                    {
                        dgv_SettingData.DataSource = new List<IniData>(iniDatas);
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                log.SettingAddlog("配置界面初始化异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }
        #endregion

        #region 配置参数
        //初始化系统配置文件
        private void InitDataGridViewData()
        {
            try
            {
                IniData iniData = new IniData();
                iniDatas.Add(iniData);
                InitDataGridView(dgv_SettingData, iniDatas);
            }
            catch (Exception ex)
            {
                log.SettingAddlog("初始化所有GataGridView数据控件时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }

        //初始化DataGridView
        public void InitDataGridView<T>(DataGridView dataGridView, List<T> data)
        {
            if (dataGridView.RowCount == 0)
            {
                BeginInvoke(new Action(() =>
                {
                    try
                    {
                        dataGridView.DataSource = new List<T>(data);
                        if (dataGridView.RowCount > 0)
                        {
                            dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                        }
                    }
                    catch (Exception ex)
                    {
                        log.SettingAddlog("GataGridView初始化行时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
                    }
                }));
            }
        }

        //增加行并刷新表格DataGridView
        public void AddDataGridView<T>(DataGridView dataGridView, List<T> data)
        {
            BeginInvoke(new Action(() =>
            {
                try
                {
                    dataGridView.DataSource = new List<T>(data);
                    if (iniDatas.Count > 0)
                    {
                        dataGridView.FirstDisplayedScrollingRowIndex = dataGridView.RowCount - 1;
                    }
                    string json = JsonConvert.SerializeObject(data);
                    File.WriteAllText(iniPath, json);
                }
                catch (Exception ex)
                {
                    log.SettingAddlog("增加行并刷新表格DataGridView时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
                }
            }));
        }

        //DataGridView排序
        private void SortCore(DataGridViewCellEventArgs e)
        {
            try
            {
                List<IniData> lst = new List<IniData>();
                lst = iniDatas.OrderByDescending(s => s.group).ToList();
                BindingList<IniData> str = new BindingList<IniData>(lst);
                iniDatas = new System.Collections.Generic.List<IniData>(str);
                dgv_SettingData.DataSource = iniDatas;
            }
            catch (Exception ex)
            {
                log.SettingAddlog("配置参数DataGridView排序时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }
        #endregion

        /// <summary>
        /// 删除数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dgv_SettingData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //点击button按钮事件
                if (dgv_SettingData.Columns[e.ColumnIndex].Name == "delete" && e.RowIndex >= 0)
                {
                    //说明点击的列是DataGridViewButtonColumn列
                    DataGridViewColumn column = dgv_SettingData.Columns[e.ColumnIndex];
                    int row = dgv_SettingData.CurrentCellAddress.Y + 1;
                    //string username = Convert.ToString(dgv_DataInfo.CurrentRow.Cells[1].Value);
                    iniDatas.RemoveAt(row - 1);
                    dgv_SettingData.DataSource = new List<IniData>(iniDatas);
                    //当行数小于1时创建
                    if (dgv_SettingData.RowCount < 1 || !(dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[0].Value == null && dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[1].Value == null && dgv_SettingData.Rows[dgv_SettingData.RowCount - 1].Cells[2].Value == null))
                    {
                        IniData iniData = new IniData();
                        iniData.delete = true;
                        iniDatas.Add(iniData);
                        AddDataGridView(dgv_SettingData, iniDatas);
                    }
                    else
                    {
                        string json = JsonConvert.SerializeObject(iniDatas);
                        File.WriteAllText(iniPath, json);
                    }
                }
            }
            catch (Exception ex)
            {
                log.SettingAddlog("配置参数删除行时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }

        private void dgv_SettingData_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if ((dgv_SettingData.CurrentCellAddress.Y + 1) == dgv_SettingData.RowCount)
                {
                    BeginInvoke(new Action(() =>
                    {
                        IniData iniData = new IniData();
                        iniData.delete = true;
                        iniDatas.Add(iniData);
                        dgv_SettingData.DataSource = new List<IniData>(iniDatas);
                        if (iniDatas.Count > 0)
                        {
                            dgv_SettingData.FirstDisplayedScrollingRowIndex = dgv_SettingData.RowCount - 1;
                        }
                        string json = JsonConvert.SerializeObject(iniDatas);
                        File.WriteAllText(iniPath, json);
                        SortCore(e);
                        dgv_SettingData.Refresh();
                        //LoadData(fDatas, formulaDatas);
                        dgv_SettingData.CurrentCell = null; // 选中第一行第一个单元格
                        // 强制显示第一行
                        dgv_SettingData.FirstDisplayedScrollingRowIndex = dgv_SettingData.RowCount - 1;
                    }));
                }
                else
                {
                    string json = JsonConvert.SerializeObject(iniDatas);
                    File.WriteAllText(iniPath, json);
                }
            }
            catch (Exception ex)
            {
                log.SettingAddlog("配置参数更改行数据值时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }

        private void dgv_SettingData_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            try
            {
                var dgv = sender as DataGridView;
                if (dgv != null)
                {
                    Rectangle rect = new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv.RowHeadersWidth - 4, e.RowBounds.Height);
                    TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), dgv.RowHeadersDefaultCellStyle.Font, rect, dgv.RowHeadersDefaultCellStyle.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Right);
                }
            }
            catch (Exception ex)
            {
                log.SettingAddlog("配置参数显示行号时发生异常：" + ex.Message + Regex.Split(ex.StackTrace, "cs:")[1], 2);
            }
        }
    }
}

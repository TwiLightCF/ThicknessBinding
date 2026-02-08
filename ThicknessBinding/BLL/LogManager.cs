using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThicknessBinding.DAL;

namespace ThicknessBinding.BLL
{
    public class LogManager
    {
        private ListView _listView1;
        private ListView _listView2;
        private ListView _listView3;
        private ListView _listView4;
        private ListView _listView5;
        private LogHelper logHelper = new LogHelper();
        //创建文件夹
        private string autoLogPath = Environment.CurrentDirectory + "\\Autolog";
        private string manualLogPath = Environment.CurrentDirectory + "\\ManualLog";
        private string queryLogPath = Environment.CurrentDirectory + "\\QueryLog";
        private string VLogPath = Environment.CurrentDirectory + "\\GetVLog";
        private string settingLogPath = Environment.CurrentDirectory + "\\SettingLog";

        public LogManager(ListView control1, ListView control2, ListView control3, ListView control4)
        {
            _listView1 = control1;
            _listView2 = control2;
            _listView3 = control3;
            _listView4 = control4;
        }

        public LogManager(ListView control5)
        {
            _listView5 = control5;
        }
        public LogManager()
        {

        }


        //public void Init(ListView control1, ListView control2, ListView control3, ListView control4)
        //{
        //    _listView1 = control1;
        //    _listView2 = control2;
        //    _listView3 = control3;
        //    _listView4 = control4;
        //}

        /// <summary>
        /// 自动运行界面日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="imageIndex"></param>
        public void AutoAddlog(string log, int imageIndex)
        {
            if (_listView1 != null)
            {
                if (_listView1.InvokeRequired)
                {
                    _listView1.Invoke(new Action(() =>
                    {
                        var item = _listView1.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                        item.SubItems.Add(log);
                        item.EnsureVisible();
                        logHelper.WriteLog(autoLogPath, log);
                    }));
                }
                else
                {
                    var item = _listView1.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                    item.SubItems.Add(log);
                    item.EnsureVisible();
                    logHelper.WriteLog(autoLogPath, log);
                }
            }
            return;
        }

        /// <summary>
        /// 操作界面日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="imageIndex"></param>
        public void ManualAddlog(string log, int imageIndex)
        {
            if (_listView2 != null)
            {
                if (_listView2.InvokeRequired)
                {
                    _listView2.Invoke(new Action(() =>
                    {
                        var item = _listView2.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                        item.SubItems.Add(log);
                        item.EnsureVisible();
                        logHelper.WriteLog(manualLogPath, log);
                    }));
                }
                else
                {
                    var item = _listView2.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                    item.SubItems.Add(log);
                    item.EnsureVisible();
                    logHelper.WriteLog(manualLogPath, log);
                }
            }
            return;
        }
        /// <summary>
        /// 查询界面添加日志
        /// </summary>
        /// <param name="log"></param>
        /// <param name="imageIndex"></param>
        public void QueryAddlog(string log, int imageIndex)
        {
            if (_listView3 != null)
            {
                if (_listView3.InvokeRequired)
                {
                    _listView3.Invoke(new Action(() =>
                    {
                        var item = _listView3.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                        item.SubItems.Add(log);
                        item.EnsureVisible();
                        logHelper.WriteLog(queryLogPath, log);
                    }));
                }
                else
                {
                    var item = _listView3.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                    item.SubItems.Add(log);
                    item.EnsureVisible();
                    logHelper.WriteLog(queryLogPath, log);
                }
            }
            return;
        }

        /// <summary>
        /// 电压查询界面
        /// </summary>
        /// <param name="log"></param>
        /// <param name="imageIndex"></param>
        public void VAddlog(string log, int imageIndex)
        {
            if (_listView4 != null)
            {
                if (_listView4.InvokeRequired)
                {
                    _listView4.Invoke(new Action(() =>
                    {
                        var item = _listView4.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                        item.SubItems.Add(log);
                        item.EnsureVisible();
                        logHelper.WriteLog(VLogPath, log);
                    }));
                }
                else
                {
                    var item = _listView4.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                    item.SubItems.Add(log);
                    item.EnsureVisible();
                    logHelper.WriteLog(VLogPath, log);
                }
            }
            return;
        }

        public void SettingAddlog(string log, int imageIndex)
        {
            if (_listView5 != null)
            {
                if (_listView5.InvokeRequired)
                {
                    _listView5.Invoke(new Action(() =>
                    {
                        var item = _listView5.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                        item.SubItems.Add(log);
                        item.EnsureVisible();
                        logHelper.WriteLog(settingLogPath, log);
                    }));
                }
                else
                {
                    var item = _listView5.Items.Add(DateTime.Now.ToString("yyyyMMdd HH:mm:ss"), imageIndex);
                    item.SubItems.Add(log);
                    item.EnsureVisible();
                    logHelper.WriteLog(settingLogPath, log);
                }
            }
            return;
        }
    }
}

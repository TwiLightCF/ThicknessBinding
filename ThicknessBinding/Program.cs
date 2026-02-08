using Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThicknessBinding
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            LoggerHelper.Init(); // ✅ 初始化日志

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;     //只捕获try-catch以外的
            Application.ThreadException += Application_ThreadException;
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            bool isTaked;
            Mutex mutex = new Mutex(true, "ThicknessBindingMutex", out isTaked);
            if (isTaked)
            {
                Application.Run(new MainForm());
                mutex.ReleaseMutex();
            }
            else
            {
                MessageBox.Show("程序正在运行中，请勿重复启动！");
                Application.Exit();
            }

            LoggerHelper.Close(); // ✅ 程序退出时释放日志资源
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            Exception ex = e.Exception;
            LoggerHelper.Error(ex + "全局捕获得到异常：");
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = (Exception)e.ExceptionObject;
            LoggerHelper.Error(ex + "全局捕获得到异常");
        }
    }
}

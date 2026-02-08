using Serilog;
using Serilog.Formatting.Display;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging
{
    public static class LoggerHelper
    {
        public static void Init()
        {
            Log.Logger = new LoggerConfiguration()
                        .WriteTo.File(new MessageTemplateTextFormatter("[{Level:u3}] {Timestamp:HH:mm:ss:fff} {Message:lj}{NewLine}{Exception}"),// E:\\运行日志\\.dat
                Path.Combine("E:\\运行日志", ".log"), rollingInterval: RollingInterval.Day,
                rollOnFileSizeLimit: true, fileSizeLimitBytes: 15728640, retainedFileCountLimit: 365)
                        //设置保存路径，按日期命名log文件，设置log大小限制，设置大小上限，设置保存日期
                        //15M单个文件大小上限
                        .CreateLogger();
        }

        public static void Close()
        {
            Log.CloseAndFlush();
        }

        public static void Info(string message)
        {
            Log.Information(message);
        }

        public static void Debug(string message)
        {
            Log.Debug(message);
        }

        public static void Warn(string message)
        {
            Log.Warning(message);
        }

        public static void Error(string message, Exception ex = null)
        {
            if (ex == null)
                Log.Error(message);
            else
                Log.Error(ex, message);
        }

        public static void Fatal(string message, Exception ex = null)
        {
            if (ex == null)
                Log.Fatal(message);
            else
                Log.Fatal(ex, message);
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.DAL
{
    public class IniHelper
    {
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string value, string filePath);

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string key, string value, string filePath);

        [DllImport("kernel32")]
        private static extern long GetPrivateProfileString(string section, string key, string def, StringBuilder stringBuilder, int size, string filePath);

        [DllImport("kernel32")]
        private static extern long GetPrivateProfileString(string key, string def, StringBuilder stringBuilder, int size, string filePath);

        private readonly string _iniPath;

        public IniHelper(string iniPath = null)
        {
            _iniPath = iniPath ?? Path.Combine(Environment.CurrentDirectory, "ControlSetting.ini");
        }

        public bool Write(string section, string key, string value)
        {
            if (!File.Exists(_iniPath))
                File.Create(_iniPath).Close();

            long result = WritePrivateProfileString(section, key, value, _iniPath);
            return result != 0;
        }
        public bool Write(string key, string value)
        {
            if (!File.Exists(_iniPath))
                File.Create(_iniPath).Close();

            long result = WritePrivateProfileString(key, value, _iniPath);
            return result != 0;
        }

        public string Read(string section, string key, string defaultValue)
        {
            if (!File.Exists(_iniPath)) return null;

            StringBuilder sb = new StringBuilder(1024);
            GetPrivateProfileString(section, key, defaultValue, sb, sb.Capacity, _iniPath);
            return sb.ToString();
        }
        public string Read(string key, string defaultValue)
        {
            if (!File.Exists(_iniPath)) return null;

            StringBuilder sb = new StringBuilder(1024);
            GetPrivateProfileString(key, defaultValue, sb, sb.Capacity, _iniPath);
            return sb.ToString();
        }
    }
}

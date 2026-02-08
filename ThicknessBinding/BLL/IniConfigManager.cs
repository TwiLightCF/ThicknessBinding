using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.DAL;

namespace ThicknessBinding.BLL
{
    public class IniConfigManager
    {
        private readonly IniHelper _iniDal;

        public IniConfigManager(string iniPath = null)
        {
            _iniDal = new IniHelper(iniPath);
        }

        public bool SaveSetting(string section, string key, string value)
        {
            try
            {
                return _iniDal.Write(section, key, value);
            }
            catch (Exception ex)
            {
                throw new Exception("保存配置失败：" + ex.Message);
            }
        }

        public bool SaveSetting(string key, string value)
        {
            try
            {
                return _iniDal.Write(key, value);
            }
            catch (Exception ex)
            {
                throw new Exception("保存配置失败：" + ex.Message);
            }
        }

        public string LoadSetting(string section, string key, string defaultValue = "")
        {
            try
            {
                return _iniDal.Read(section, key, defaultValue);
            }
            catch (Exception ex)
            {
                throw new Exception("读取配置失败：" + ex.Message);
            }
        }

        public string LoadSetting(string key, string defaultValue = "")
        {
            try
            {
                return _iniDal.Read(key, defaultValue);
            }
            catch (Exception ex)
            {
                throw new Exception("读取配置失败：" + ex.Message);
            }
        }
    }
}

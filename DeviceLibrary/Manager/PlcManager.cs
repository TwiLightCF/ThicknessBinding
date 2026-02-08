using CCD.DeviceLibrary.Attributes;
using CCD.DeviceLibrary.Interface;
using CCD.DeviceLibrary.Parameter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Manager
{
    public static class PlcManager
    {
        public static PlcParameterBase Parameters { get; set; }       //全部的PLC配置参数
        public static readonly Dictionary<string, PlcBase> Plcs = new Dictionary<string, PlcBase>();     //PLC实体对照PLC名称 字典
        private static readonly Dictionary<string, Type> PlcCategoryCollection = new Dictionary<string, Type>();        //有PLC特性PlcCategory的类 字典

        static PlcManager()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (var type in assembly.GetTypes())
            {
                DeviceAttribute attribute = (DeviceAttribute)type.GetCustomAttribute(typeof(DeviceAttribute));
                if (attribute != null)
                {
                    PlcCategoryCollection.Add(attribute.DeviceType, type);
                }
            }
        }

        #region 创建PLC对象

        /// <summary>
        /// 根据类名进行构建PLC对象
        /// </summary>
        /// <param name="plcCategroy"></param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        public static PlcBase CreatePLC(string plcCategroy, string name, PlcParameterBase plcBase)
        {
            Type type;
            if (!PlcCategoryCollection.TryGetValue(plcCategroy, out type))
            {
                //Log.Error($"不存在{plcCategroy}型号PLC对象，请检查程序确认构建正确。");
                return null;
            }
            try
            {
                PlcBase plc = (PlcBase)Activator.CreateInstance(type, new object[] { name });
                plc.Parameter = plcBase;

                Plcs.Add(plc.Name, plc);
                //plc.Connect();
                return plc;
            }
            catch (Exception e)
            {
                //Log.Error(e, $"构建{plcCategroy}型号PLC出错！请检查错误信息。");
                return null;
            }
        }

        #endregion
    }
}

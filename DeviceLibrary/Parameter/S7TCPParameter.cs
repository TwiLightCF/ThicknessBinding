using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Parameter
{
    public class S7TCPParameter : PlcParameterBase
    {
        public string IP { get; set; }
        public string CpuEnum { get; set; }

        /// <summary>
        /// 使用默认值构造，IP为空
        /// </summary>
        private S7TCPParameter()
        {
            IP = "192.168.100.1";
            CpuEnum = "S71500";
        }

        public S7TCPParameter(string iP, string cpuEnum)
        {
            IP = iP;
            CpuEnum = cpuEnum;
        }

        public static S7TCPParameter DefaultParam()
        {
            return new S7TCPParameter();
        }
    }
}

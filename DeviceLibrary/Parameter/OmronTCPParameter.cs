using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CCD.DeviceLibrary.Parameter
{
    public class OmronTCPParameter : PlcParameterBase
    {
        public string IP { get; set; }
        public int Port { get; set; }

        /// <summary>
        /// 使用默认值构造，IP为空
        /// </summary>
        private OmronTCPParameter()
        {
            IP = "192.168.100.1";
            Port = 9600;
        }

        public OmronTCPParameter(string iP, int port)
        {
            IP = iP;
            Port = port;
        }

        public static OmronTCPParameter DefaultParam()
        {
            return new OmronTCPParameter();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    public class SendMESJsonData
    {
        public string signid;
        public string serviceId;
        public string taskId;
        public string LineCode;
        public string cellQty;
        public string type;
        public List<Code> data;
    }
    public class Code
    {
        public string cellBarCode;
    }
}

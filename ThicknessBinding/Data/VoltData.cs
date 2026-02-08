using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.Data
{
    public class VoltData
    {
        public DateTime DateTime { get; set; } = DateTime.Now;//当前时间
        public string LoadTime
        {
            get
            {
                return DateTime.ToString("yyyyMMdd HH:mm:ss");//上传日期
            }
        }//上传时间
        public string cellBarCode { get; set; } = string.Empty;//
        public string V { get; set; } = string.Empty;//
    }
}

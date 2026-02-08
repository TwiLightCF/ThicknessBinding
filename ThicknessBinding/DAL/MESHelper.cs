using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using ThicknessBinding.Data;

namespace ThicknessBinding.DAL
{
    public class MESHelper
    {
        public string conURL { get; set; } = string.Empty;
        public MESHelper(string conUrl)
        {
            conURL = conUrl;
        }
        //获取档位
        public string GetGrade(List<string> strCode, string type)
        {
            try
            {
                string strJson = DataJson(strCode, type);
                DateTime dateTime1 = DateTime.Now;
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(conURL);
                request.Method = "POST";
                request.ReadWriteTimeout = 5000;
                request.ContentType = "application/json";
                StreamWriter writer = new StreamWriter(request.GetRequestStream(), Encoding.Default);
                writer.Write(strJson);
                writer.Flush();
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                string encoding = response.ContentEncoding;
                if (encoding == null || encoding.Length < 1)
                {
                    encoding = "UTF-8";
                }
                StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.GetEncoding(encoding));
                string retString = reader.ReadToEnd();
                DateTime dateTime2 = DateTime.Now;
                var he = dateTime2 - dateTime1;
                return retString;
            }
            catch (Exception ex)
            {
                throw new Exception("获取MES档位异常：" + ex.Message);
            }
        }

        //数据转Json
        private string DataJson(List<string> strCode, string type)
        {
            try
            {
                string barcode = strCode[0];
                string str = JsonConvert.SerializeObject(barcode);

                JsonData jsonData = new JsonData()
                {
                    type = type,
                    data = str
                };
                return JsonConvert.SerializeObject(jsonData);
            }
            catch (Exception ex)
            {
                throw new Exception("数据转Json格式异常：" + ex.Message);
            }
        }
    }
}

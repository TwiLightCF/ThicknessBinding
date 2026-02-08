using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThicknessBinding.DAL
{
    public class LogHelper
    {
        /// <summary>
        /// 创建记录日志函数
        /// </summary>
        /// <param name="bashPath"></param>
        /// <param name="log"></param>
        /// <exception cref="Exception"></exception>
        public void WriteLog(string bashPath, string log)
        {
            try
            {
                if (!Directory.Exists(bashPath))
                {
                    Directory.CreateDirectory(bashPath);
                }
                string filePath = bashPath + "\\" + DateTime.Now.ToString("yyyyMMdd") + ".txt";

                File.AppendAllText(filePath, System.DateTime.Now.ToString("yyyyMMdd HH:mm:ss") + " ： " + log + Environment.NewLine);
            }
            catch (Exception ex)
            {
                throw new Exception("日志记录异常：" + " ： " + ex.Message + Environment.NewLine);
            }
        }

        /// <summary>
        /// 加载文件
        /// </summary>
        /// <param name="FilePath"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<string> LoadFile(string FilePath)
        {
            try
            {
                string[] log = File.ReadAllLines(FilePath);
                List<string> Info = new List<string>();
                for (int i = 0; i < log.Length; i++)
                {
                    Info.Add(log[i]);
                }
                return Info;
            }
            catch (Exception ex)
            {
                throw new Exception("日志加载异常：" + " ： " + ex.Message + Environment.NewLine);
            }

        }
    }
}

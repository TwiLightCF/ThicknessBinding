using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace SoftLogin
{
    public class Common
    {
        static public void ShowErrBox(string title, Exception e, string info = "")
        {
            MessageBox.Show("错误信息：" + e.Message + (info == "" ? "" : "\n" + info) + "\r\n" + "错误源：" + e.StackTrace,
                title, MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);  //MessageBoxOptions.DefaultDesktopOnly
        }

        static public void ShowErrBox(string title, string info)
        {
            MessageBox.Show("错误信息：" + (info == "" ? "" : "\n" + info) + "\r\n", title,
                MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);
        }

        public static string ObjToJson(object Source)
        {
            return new JavaScriptSerializer().Serialize(Source);
        }

        public static T JsonToObj<T>(string Json)
        {
            return new JavaScriptSerializer().Deserialize<T>(Json);
        }

    }
}

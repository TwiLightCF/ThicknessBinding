using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftLogin
{
    [Serializable]
    public class LoginParameter
    {
        /// <summary>
        /// 用户数据列表
        /// </summary>
        public List<User> Users { get; set; } = new List<User>();
        /// <summary>
        /// 启用定时注销定时器标志，t时会启动定时注销
        /// </summary>
        public bool LogoutTimerFlag
        {
            get;set;
        }
    }
}

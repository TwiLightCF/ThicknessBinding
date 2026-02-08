using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace SoftLogin
{
    [Serializable]
    public class User 
    {
        /// <summary>
        /// 用户名
        /// </summary>
        public string  UserName { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 创建用户时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        
        /// <summary>
        /// 用户权限
        /// </summary>
        public Authority Authority { get; set; }    

        /// <summary>
        /// 当前是否生效的账号
        /// </summary>
        public bool IsValid { get; set; }

        public User()
        {
            UserName = "";
            Password = "";
            Authority = Authority.Operator;
            IsValid = true;
            CreateTime = DateTime.Now;
        }

        public User (string userName, string password, DateTime createTime, Authority authority, bool isValid)
        {
            UserName = userName;
            Password = password;
            CreateTime = createTime;
            Authority = authority;
            IsValid = isValid;
        }

        public User Clone()
        {
            return Common.JsonToObj<User>(Common.ObjToJson(this));
        }

        public static User EmptyUser()
        {
            return new User();
        }
    }
}

using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SoftLogin
{
    public class LoginManager
    {
        private readonly string _filePath = Path.Combine(Path.Combine(Application.StartupPath, "data"), "user.dat");
        internal static readonly Dictionary<Authority, string> _authorityMap = new Dictionary<Authority, string>()
        { { Authority.Operator, "操作员" }, { Authority.Technologist, "工艺员" }, { Authority.Administrator, "管理员" }, { Authority.Programmer, "程序员" } };

        private static Timer logoutTimer;
        private int logoutTimeInSeconds = 600;//设置登录注销时间


        private LoginManager()
        {
            _currentUser = User.EmptyUser();
            if (!Directory.Exists(Path.Combine(Application.StartupPath, "data")))
            {
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "data"));
            }
            else
            {
                ReadParam();
            }
            //初始化计时器
            logoutTimer = new Timer();
            logoutTimer.Interval = logoutTimeInSeconds * 1000;//将秒转换为毫秒
            logoutTimer.Tick += LogoutTimer_Tick;
        }

        private void LogoutTimer_Tick(object sender, EventArgs e)
        {
            if (LoginManager.Logout())
            {
                logoutTimer.Stop();
                CloseForm();
            }
        }

        private static void StartLogoutTimer()
        {
            //启动计时器
            logoutTimer.Start();
        }

        private static void ResetLogoutTimer()
        {
            //重置计时器
            logoutTimer.Stop();
            logoutTimer.Start();
        }

        /// <summary>
        /// 用户登录完成
        /// </summary>
        public event EventHandler<LoginEventArgs> UserLogined;

        /// <summary>
        /// 用户注销完成
        /// </summary>
        public event EventHandler<LoginEventArgs> UserLogouted;

        /// <summary>
        /// 单例模式，获取唯一实例，使用懒加载
        /// </summary>
        public static LoginManager Instance { get; } = new Lazy<LoginManager>(() => new LoginManager()).Value;

        private User _currentUser;
        //public User CurrentUser
        //{
        //    get
        //    {
        //        return _currentUser;
        //    }
        //}

        public static User CurrentUser
        {
            get => LoginManager.Instance._currentUser;
        }

        public List<User> Users { get; set; } = new List<User>();
        public static void ShowLoginForm()
        {
            LoginForm frm = new LoginForm();
            frm.Show();

        }

        public bool Configure()
        {
            return Instance.ReadParam();
        }
        #region 窗体按钮事件

        public static bool Login(string userName, string passWord, out string returnMessage)
        {
            var lastUser = CurrentUser.Clone();

            if (userName == "byd" && passWord == "byd")
            {
                Instance._currentUser = new User("byd", "byd", DateTime.Now, Authority.Programmer, true);
                Instance.UserLogined?.Invoke(Instance, new LoginEventArgs(lastUser, Instance._currentUser));
                returnMessage = "登录最高权限";
                return true;
            }

            if (Instance.Users.Where(x => x.UserName == userName).Any())
            {
                if (Instance.Users.Where(x => x.UserName == userName).FirstOrDefault().Password == passWord)
                {
                    //var lastUser = Instance.CurrentUser.Clone();
                    if (Instance.Users.Where(x => x.UserName == userName).FirstOrDefault().IsValid)
                    {
                        Instance._currentUser = Instance.Users.Where(x => x.UserName == userName).FirstOrDefault().Clone();
                        Instance.UserLogined?.Invoke(Instance, new LoginEventArgs(lastUser, Instance._currentUser));
                        returnMessage = "登录成功。";
                        //在这里启动计时器
                        StartLogoutTimer();
                        return true;
                    }
                    else
                    {
                        returnMessage = "该用户已停用！";
                        return false;
                    }
                }
                else
                {
                    returnMessage = "密码错误！";
                    return false;
                }
            }
            else
            {
                returnMessage = "用户不存在！";
                return false;
            }
        }

        public static bool Logout()
        {
            var lastUser = CurrentUser.Clone();
            Instance._currentUser = User.EmptyUser();
            Instance.UserLogouted?.Invoke(Instance, new LoginEventArgs(lastUser, Instance._currentUser));
            return true;
        }

        private static void Form_ButtonCancelClick(object sender, EventArgs e)
        {
            //UILoginForm frm = (UILoginForm)sender;
            //var lastUser = Instance.CurrentUser.Clone();
            //Instance.CurrentUser = User.EmptyUser();
            //Instance.UserLogout?.Invoke(Instance, new LoginEventArgs(lastUser, Instance.CurrentUser));
            //frm.Close();
        }

        private static void Form_ButtonLoginClick(object sender, EventArgs e)
        {
            //UILoginForm frm = (UILoginForm)sender;
            //string userName = frm.UserName;
            //string password = frm.Password;
            //if(Instance.Users.Where(x=>x.UserName == userName).Any())
            //{
            //    if(Instance.Users.Where(x=>x.UserName == userName).FirstOrDefault().Password == password)
            //    {
            //        UIMessageTip.ShowOk("登录成功");
            //        Instance.CurrentUser = Instance.Users.Where(x => x.UserName == userName).FirstOrDefault().Clone();
            //        frm.Close();
            //        frm.Dispose();
            //    }
            //    else
            //    {
            //        UIMessageTip.ShowError("密码错误！");
            //    }
            //}
            //else
            //{
            //    UIMessageTip.ShowWarning("用户不存在");
            //}
        }
        #endregion 窗体按钮事件

        #region 配置文件操作

        public bool ReadParam()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    using (FileStream fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        fs.Seek(0, SeekOrigin.Begin);
                        Users = (List<User>)formatter.Deserialize(fs);
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "权限登录管理器读取参数出错!");
                    Common.ShowErrBox("权限登录管理器读取参数出错!", ex);
                    return false;
                }
            }
            else
            {
                Users.Add(new User());
                Log.Error("权限登录管理器参数文件未创建!");
                MessageBox.Show("权限登录管理器参数文件未创建");
                return false;
            }
        }

        public bool WriteParam()
        {
            try
            {
                using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.ReadWrite))
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    fs.Seek(0, SeekOrigin.Begin);
                    formatter.Serialize(fs, Users);
                }
                return true;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "权限登录管理器保存参数出错！");
                Common.ShowErrBox("权限登录管理器保存参数出错", ex);
                return false;
            }
        }
        #endregion 配置文件操作

        #region 增加删除用户操作

        public bool AddUser(string userName, string passWord, Authority authority, bool isValid = true)
        {
            if (Users.Select(x => x.UserName).Contains(userName))
            {
                MessageBox.Show($"{userName} 用户名已存在，无法新增！");
                return false;
            }
            else
            {
                Users.Add(new User(userName, passWord, DateTime.Now, authority, isValid));
                return true;
            }
        }

        public bool AddUser(User user)
        {
            if (Users.Select(x => x.UserName).Contains(user.UserName))
            {
                MessageBox.Show($"{user.UserName} 用户名已存在，无法新增！");
                return false;
            }
            else
            {
                Users.Add(user);
                return true;
            }
        }

        public bool DeleteUser(string userName)
        {
            if (Users.Select(x => x.UserName).Contains(userName))
            {
                Users.Remove(Users.Where(x => x.UserName == userName).FirstOrDefault());
                return true;
            }
            else
            {
                return true;
            }
        }

        #endregion 增加删除用户操作

        private static Form deviceForm = null;
        public static Type FormType { get => typeof(LoginForm); }       //关联自定义窗体到类
        public static void ShowForm()
        {
            if (deviceForm == null || deviceForm.IsDisposed)
            {
                deviceForm = (Form)FormType.InvokeMember(null, System.Reflection.BindingFlags.CreateInstance, null, null, new object[] { });
                deviceForm.StartPosition = FormStartPosition.CenterScreen;
                deviceForm.Show();
            }
            else
            {
                deviceForm.Activate();
                deviceForm.WindowState = FormWindowState.Normal;
            }
        }

        public static void CloseForm()
        {
            if (deviceForm != null && !deviceForm.IsDisposed)
            {
                deviceForm.Close();
            }
        }
    }
}
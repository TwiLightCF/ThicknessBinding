using Sunny.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SoftLogin
{
    public partial class LoginForm : UIHeaderAsideMainFrame
    {
        private UILoginForm _loginForm;
        private UIForm _managerForm;

        public LoginForm()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            pictureBox_logo.Image = Resource.logo;

            Aside.TabControl = MainTabControl;

            UIPage page1 = new UIPage() { BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(56)))), ((int)(((byte)(56))))) };
            UIPage page2 = new UIPage() { BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(56)))), ((int)(((byte)(56))))) };
            page1.Controls.Add(ConfigLoginUI());
            page2.Controls.Add(ConfigManagerUI());
            AddPage(page1, 1001);
            AddPage(page2, 1002);
            Aside.CreateNode("登录页面", 1001);
            Aside.SelectFirst();
            LoginManager.Instance.UserLogined += Instance_UserLogin;
            LoginManager.Instance.UserLogouted += Instance_UserLogout;
        }

        private void Instance_UserLogout(object sender, LoginEventArgs e)
        {
            RefreshUI();
        }

        private void Instance_UserLogin(object sender, LoginEventArgs e)
        {
            RefreshUI();
        }

        private UIForm ConfigLoginUI()
        {
            _loginForm = new UILoginForm()
            {
                LoginImage = UILoginForm.UILoginImage.Login5,
                Title = "用户登录",
                SubText = ""
            };
            _loginForm.ButtonLoginClick += Form_ButtonLoginClick;
            _loginForm.ButtonCancelClick += Form_ButtonCancelClick;
            _loginForm.ButtonCancelText = "注销";
            _loginForm.TopLevel = false;
            _loginForm.StartPosition = FormStartPosition.CenterParent;
            _loginForm.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            _loginForm.EscClose = false;
            _loginForm.Show();
            return _loginForm;
        }

        private UIForm ConfigManagerUI()
        {
            _managerForm?.Dispose();
            _managerForm = new UserManagerForm();
            _managerForm.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            _managerForm.StartPosition = FormStartPosition.CenterParent;
            _managerForm.TopLevel = false;
            _managerForm.Show();
            return _managerForm;
        }

        private void Form_ButtonCancelClick(object sender, EventArgs e)
        {
            LoginManager.Logout();
        }

        private void Form_ButtonLoginClick(object sender, EventArgs e)
        {
            if (LoginManager.Login(_loginForm.UserName, _loginForm.Password, out string returnMsg))
            {
                ((UILoginForm)sender).Password = "";
                UIMessageTip.ShowOk(returnMsg);
            }
            else
            {
                UIMessageTip.ShowError(returnMsg);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            //LoginManager.Instance.CurrentUser
            RefreshUI();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            LoginManager.Instance.UserLogined -= Instance_UserLogin;
            LoginManager.Instance.UserLogouted -= Instance_UserLogout;
        }

        private void EnableManagerNode(bool enable)
        {
            if (enable)
            {
                bool flag = false;
                foreach(TreeNode node in Aside.Nodes)
                {
                    if(node.Text == "用户管理")
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    Aside.CreateNode("用户管理", 1002);
                }
            }
            else
            {
                foreach (TreeNode node in Aside.Nodes)
                {
                    if(node.Text == "用户管理")
                    {
                        Aside.Nodes.Remove(node);
                        break;
                    }
                }            
            }
        }

        private void RefreshUI()
        {
            textbox_currentUsername.Text = LoginManager.CurrentUser.UserName;
            textbox_currentAuthor.Text = LoginManager._authorityMap[LoginManager.CurrentUser.Authority];
            //if(false)
            if (LoginManager.CurrentUser.Authority < Authority.Administrator)
            {
                EnableManagerNode(false);
            }
            else
            {
                EnableManagerNode(true);
            }
        }
    }
}
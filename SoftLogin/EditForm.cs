using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization.Configuration;

namespace SoftLogin
{
    public partial class EditForm : UIEditForm
    {
        private readonly Dictionary<Authority, string> _authority = LoginManager._authorityMap;

        private User _user;
        public User User
        {
            get
            {
                if(_user == null)
                {
                    _user = new User();
                }
                _user.UserName = textbox_username.Text;
                _user.Password = textbox_Password.Text;
                _user.CreateTime =  DateTime.Parse(textbox_CreateDate.Text);
                _user.Authority = _authority.Where(x => x.Value == combox_Author.Text).FirstOrDefault().Key;
                _user.IsValid = rbActive.Checked;
                return _user;
            }
            set
            {
                textbox_username.Text = value.UserName;
                textbox_Password.Text = value.Password;
                textbox_CreateDate.Text = value.CreateTime.ToLongDateString();
                combox_Author.SelectedItem = _authority[value.Authority];
                rbActive.Checked = value.IsValid;
                rbUnActive.Checked = !value.IsValid;
                _user=value;
            }
        }

        /// <summary>
        /// 标记是新增用户还是编辑用户
        /// </summary>
        public bool EditFlag=false;

        public EditForm()
        {
            InitializeComponent();
            combox_Author.Items.Clear();
            combox_Author.DataSource = _authority.Values.ToList();
            
        }

        protected override bool CheckData()
        {
            return CheckEmpty(textbox_username, "请输入用户名")
                   && CheckEmpty(textbox_Password, "请输入密码")
                   && (EditFlag || CheckRepetition());
        }

        private bool CheckRepetition()
        {
             bool result = !LoginManager.Instance.Users.Where(x => x.UserName == textbox_username.Text).Any();
            if (!result)
            {
                ShowWarningDialog("禁止重复用户名！");
                textbox_username.Focus();
            }
            return result;
        }

        private void EditForm_Load(object sender, EventArgs e)
        {
            if (!EditFlag)
            {
                textbox_CreateDate.Text = DateTime.Now.ToLongDateString();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }
    }
}

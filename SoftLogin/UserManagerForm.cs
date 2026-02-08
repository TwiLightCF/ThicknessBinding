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
using Serilog;

namespace SoftLogin
{
    public partial class UserManagerForm : UIForm
    {
        //private readonly Dictionary<Authority, string> _authorityMap = new Dictionary<Authority, string>() 
        //{ { Authority.Operator, "操作员" }, { Authority.Technologist, "工艺员" }, { Authority.Administrator, "管理员" }, { Authority.Programmer, "程序员" } };

        

        public UserManagerForm()
        {
            InitializeComponent();
            RefreshDataGridView();
            //uiDataGridView1.DefaultCellStyle.SelectionBackColor = Color.Red;
            //uiDataGridView1.DefaultCellStyle.SelectionForeColor = Color.Purple;
            //btn_deleteUser.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
        }

        private void RefreshDataGridView()
        {
            uiDataGridView1.Rows.Clear();
            int i = 1;
            var _tmpDict = LoginManager._authorityMap;
            foreach(var user in LoginManager.Instance.Users)
            {
                uiDataGridView1.AddRow(i++, user.UserName, user.Password, _tmpDict[user.Authority], user.CreateTime.ToShortDateString(),user.IsValid?"激活":"停用");
            }
        }

        private void uiSymbolButton1_Click(object sender, EventArgs e)
        {
            EditForm editForm = new EditForm();
            editForm.Render();
            editForm.ShowDialog();
            if (editForm.IsOK)
            {
                ShowSuccessDialog($"添加用户成功。用户名<{editForm.User.UserName}>");
                Log.Information($"添加用户<{editForm.User.UserName}>");
            }
            LoginManager.Instance.AddUser(editForm.User);
            editForm.Dispose();
            LoginManager.Instance.WriteParam();
            RefreshDataGridView();
        }

        private void uiSymbolButton2_Click(object sender, EventArgs e)
        {
            EditForm editForm = new EditForm();
            editForm.Render();
            editForm.EditFlag = true;
            editForm.User = LoginManager.Instance.Users[uiDataGridView1.SelectedIndex];
            editForm.ShowDialog();
            if (editForm.IsOK)
            {
                ShowSuccessDialog($"修改用户<{editForm.User.UserName}>成功。");
                Log.Information($"修改用户<{editForm.User.UserName}>");
            }
            editForm.Dispose();
            LoginManager.Instance.WriteParam();
            RefreshDataGridView();
        }

        private void btn_deleteUser_Click(object sender, EventArgs e)
        {
            if(uiDataGridView1.SelectedIndex!= -1)
            {
                if (ShowAskDialog($"确定删除用户<{LoginManager.Instance.Users[uiDataGridView1.SelectedIndex].UserName}>？"))
                {
                    LoginManager.Instance.DeleteUser(uiDataGridView1.SelectedRows[0].Cells[1].Value.ToString());
                    Log.Information($"删除用户{uiDataGridView1.SelectedRows[0].Cells[1].Value.ToString()}");
                    LoginManager.Instance.WriteParam();
                    RefreshDataGridView();
                }
            }
        }
    }
}

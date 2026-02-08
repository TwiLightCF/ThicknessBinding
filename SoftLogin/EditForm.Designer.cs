namespace SoftLogin
{
    partial class EditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiLabel5 = new Sunny.UI.UILabel();
            this.uiLabel4 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.textbox_username = new Sunny.UI.UITextBox();
            this.textbox_Password = new Sunny.UI.UITextBox();
            this.combox_Author = new Sunny.UI.UIComboBox();
            this.textbox_CreateDate = new Sunny.UI.UITextBox();
            this.rbUnActive = new Sunny.UI.UIRadioButton();
            this.rbActive = new Sunny.UI.UIRadioButton();
            this.pnlBtm.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlBtm
            // 
            this.pnlBtm.Location = new System.Drawing.Point(1, 317);
            this.pnlBtm.Size = new System.Drawing.Size(475, 55);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(347, 12);
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(232, 12);
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // uiLabel5
            // 
            this.uiLabel5.AutoSize = true;
            this.uiLabel5.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel5.Location = new System.Drawing.Point(22, 184);
            this.uiLabel5.Name = "uiLabel5";
            this.uiLabel5.Size = new System.Drawing.Size(71, 16);
            this.uiLabel5.TabIndex = 19;
            this.uiLabel5.Text = "创建日期";
            this.uiLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel4
            // 
            this.uiLabel4.AutoSize = true;
            this.uiLabel4.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel4.Location = new System.Drawing.Point(54, 142);
            this.uiLabel4.Name = "uiLabel4";
            this.uiLabel4.Size = new System.Drawing.Size(39, 16);
            this.uiLabel4.TabIndex = 18;
            this.uiLabel4.Text = "权限";
            this.uiLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel3
            // 
            this.uiLabel3.AutoSize = true;
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel3.Location = new System.Drawing.Point(54, 101);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(39, 16);
            this.uiLabel3.TabIndex = 17;
            this.uiLabel3.Text = "密码";
            this.uiLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel2
            // 
            this.uiLabel2.AutoSize = true;
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel2.Location = new System.Drawing.Point(38, 61);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(55, 16);
            this.uiLabel2.TabIndex = 16;
            this.uiLabel2.Text = "用户名";
            this.uiLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F);
            this.uiLabel1.Location = new System.Drawing.Point(22, 226);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(71, 16);
            this.uiLabel1.TabIndex = 20;
            this.uiLabel1.Text = "激活状态";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textbox_username
            // 
            this.textbox_username.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.textbox_username.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textbox_username.EnterAsTab = true;
            this.textbox_username.Font = new System.Drawing.Font("宋体", 12F);
            this.textbox_username.Location = new System.Drawing.Point(103, 53);
            this.textbox_username.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textbox_username.MinimumSize = new System.Drawing.Size(1, 16);
            this.textbox_username.Name = "textbox_username";
            this.textbox_username.Padding = new System.Windows.Forms.Padding(5);
            this.textbox_username.ShowText = false;
            this.textbox_username.Size = new System.Drawing.Size(340, 29);
            this.textbox_username.TabIndex = 0;
            this.textbox_username.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.textbox_username.Watermark = "";
            // 
            // textbox_Password
            // 
            this.textbox_Password.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.textbox_Password.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textbox_Password.EnterAsTab = true;
            this.textbox_Password.Font = new System.Drawing.Font("宋体", 12F);
            this.textbox_Password.Location = new System.Drawing.Point(103, 94);
            this.textbox_Password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textbox_Password.MinimumSize = new System.Drawing.Size(1, 16);
            this.textbox_Password.Name = "textbox_Password";
            this.textbox_Password.Padding = new System.Windows.Forms.Padding(5);
            this.textbox_Password.ShowText = false;
            this.textbox_Password.Size = new System.Drawing.Size(340, 29);
            this.textbox_Password.TabIndex = 1;
            this.textbox_Password.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.textbox_Password.Watermark = "";
            // 
            // combox_Author
            // 
            this.combox_Author.DataSource = null;
            this.combox_Author.FillColor = System.Drawing.Color.White;
            this.combox_Author.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.combox_Author.Location = new System.Drawing.Point(103, 136);
            this.combox_Author.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.combox_Author.MinimumSize = new System.Drawing.Size(63, 0);
            this.combox_Author.Name = "combox_Author";
            this.combox_Author.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.combox_Author.Size = new System.Drawing.Size(203, 29);
            this.combox_Author.TabIndex = 2;
            this.combox_Author.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.combox_Author.Watermark = "";
            // 
            // textbox_CreateDate
            // 
            this.textbox_CreateDate.ButtonSymbolOffset = new System.Drawing.Point(0, 0);
            this.textbox_CreateDate.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.textbox_CreateDate.EnterAsTab = true;
            this.textbox_CreateDate.Font = new System.Drawing.Font("宋体", 12F);
            this.textbox_CreateDate.Location = new System.Drawing.Point(102, 177);
            this.textbox_CreateDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textbox_CreateDate.MinimumSize = new System.Drawing.Size(1, 16);
            this.textbox_CreateDate.Name = "textbox_CreateDate";
            this.textbox_CreateDate.Padding = new System.Windows.Forms.Padding(5);
            this.textbox_CreateDate.ReadOnly = true;
            this.textbox_CreateDate.ShowText = false;
            this.textbox_CreateDate.Size = new System.Drawing.Size(340, 29);
            this.textbox_CreateDate.TabIndex = 24;
            this.textbox_CreateDate.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.textbox_CreateDate.Watermark = "";
            // 
            // rbUnActive
            // 
            this.rbUnActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbUnActive.Font = new System.Drawing.Font("宋体", 12F);
            this.rbUnActive.Location = new System.Drawing.Point(191, 218);
            this.rbUnActive.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbUnActive.Name = "rbUnActive";
            this.rbUnActive.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.rbUnActive.Size = new System.Drawing.Size(82, 29);
            this.rbUnActive.TabIndex = 4;
            this.rbUnActive.Text = "停用";
            // 
            // rbActive
            // 
            this.rbActive.Checked = true;
            this.rbActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rbActive.Font = new System.Drawing.Font("宋体", 12F);
            this.rbActive.Location = new System.Drawing.Point(102, 218);
            this.rbActive.MinimumSize = new System.Drawing.Size(1, 1);
            this.rbActive.Name = "rbActive";
            this.rbActive.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
            this.rbActive.Size = new System.Drawing.Size(82, 29);
            this.rbActive.TabIndex = 3;
            this.rbActive.Text = "激活";
            // 
            // EditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(477, 375);
            this.Controls.Add(this.rbUnActive);
            this.Controls.Add(this.rbActive);
            this.Controls.Add(this.textbox_CreateDate);
            this.Controls.Add(this.combox_Author);
            this.Controls.Add(this.textbox_Password);
            this.Controls.Add(this.textbox_username);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.uiLabel5);
            this.Controls.Add(this.uiLabel4);
            this.Controls.Add(this.uiLabel3);
            this.Controls.Add(this.uiLabel2);
            this.Name = "EditForm";
            this.Text = "EditForm";
            this.ZoomScaleRect = new System.Drawing.Rectangle(15, 15, 800, 450);
            this.Load += new System.EventHandler(this.EditForm_Load);
            this.Controls.SetChildIndex(this.pnlBtm, 0);
            this.Controls.SetChildIndex(this.uiLabel2, 0);
            this.Controls.SetChildIndex(this.uiLabel3, 0);
            this.Controls.SetChildIndex(this.uiLabel4, 0);
            this.Controls.SetChildIndex(this.uiLabel5, 0);
            this.Controls.SetChildIndex(this.uiLabel1, 0);
            this.Controls.SetChildIndex(this.textbox_username, 0);
            this.Controls.SetChildIndex(this.textbox_Password, 0);
            this.Controls.SetChildIndex(this.combox_Author, 0);
            this.Controls.SetChildIndex(this.textbox_CreateDate, 0);
            this.Controls.SetChildIndex(this.rbActive, 0);
            this.Controls.SetChildIndex(this.rbUnActive, 0);
            this.pnlBtm.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Sunny.UI.UILabel uiLabel5;
        private Sunny.UI.UILabel uiLabel4;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UITextBox textbox_username;
        private Sunny.UI.UITextBox textbox_Password;
        private Sunny.UI.UIComboBox combox_Author;
        private Sunny.UI.UITextBox textbox_CreateDate;
        private Sunny.UI.UIRadioButton rbUnActive;
        private Sunny.UI.UIRadioButton rbActive;
    }
}
using System;
using System.Data;
using System.Windows.Forms;
using Sunny.UI;
using Oracle.ManagedDataAccess.Client;

namespace DrinkShopSystem
{
    public partial class LoginForm : UIForm
    {
        public static string CurrentUserPhone = "";
        public static string CurrentUserName = "";
        
        public LoginForm()
        {
            this.Icon = new System.Drawing.Icon("fpc.ico");
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Text = "饮品店点餐系统 - 登录";
            this.Size = new System.Drawing.Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // 主面板
            UIPanel mainPanel = new UIPanel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Padding = new Padding(20);
            mainPanel.FillColor = System.Drawing.Color.White;
            
            // 标题
            UILabel lblTitle = new UILabel();
            lblTitle.Text = "用户登录";
            lblTitle.Font = new System.Drawing.Font("微软雅黑", 18, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(80, 160, 255);
            lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 40;
            lblTitle.Margin = new Padding(0, 0, 0, 20);
            
            // 输入框容器
            UIPanel inputPanel = new UIPanel();
            inputPanel.Dock = DockStyle.Fill;
            inputPanel.Padding = new Padding(40, 0, 40, 0);
            // inputPanel.Location = new Point(0, 80);   // 整体下移，留标题空间
            inputPanel.FillColor = System.Drawing.Color.Transparent;
            
            // 手机号输入组
            UILabel lblPhone = new UILabel();
            lblPhone.Text = "手机号";
            lblPhone.Font = new System.Drawing.Font("微软雅黑", 11);
            lblPhone.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblPhone.Location = new System.Drawing.Point(10, 10);
            lblPhone.Size = new System.Drawing.Size(80, 25);
            
            UITextBox txtPhone = new UITextBox();
            txtPhone.Name = "txtPhone";
            txtPhone.Font = new System.Drawing.Font("微软雅黑", 11);
            txtPhone.Location = new System.Drawing.Point(10, 40);
            txtPhone.Size = new System.Drawing.Size(340, 35);
            txtPhone.MaxLength = 11;
            txtPhone.RectColor = System.Drawing.Color.FromArgb(200, 200, 200);
            txtPhone.StyleCustomMode = true;
            
            // 密码输入组
            UILabel lblPwd = new UILabel();
            lblPwd.Text = "密码";
            lblPwd.Font = new System.Drawing.Font("微软雅黑", 11);
            lblPwd.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            lblPwd.Location = new System.Drawing.Point(10, 100);
            lblPwd.Size = new System.Drawing.Size(80, 25);
            
            UITextBox txtPwd = new UITextBox();
            txtPwd.Name = "txtPwd";
            txtPwd.Font = new System.Drawing.Font("微软雅黑", 11);
            txtPwd.Location = new System.Drawing.Point(10, 130);
            txtPwd.Size = new System.Drawing.Size(340, 35);
            txtPwd.PasswordChar = '*';
            txtPwd.RectColor = System.Drawing.Color.FromArgb(200, 200, 200);
            txtPwd.StyleCustomMode = true;
            
            // 按钮容器
            UIPanel buttonPanel = new UIPanel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 60;
            buttonPanel.Padding = new Padding(40, 20, 40, 20);
            buttonPanel.FillColor = System.Drawing.Color.Transparent;
            
            UIButton btnLogin = new UIButton();
            btnLogin.Text = "登录";
            btnLogin.Font = new System.Drawing.Font("微软雅黑", 11);
            btnLogin.Location = new System.Drawing.Point(40, 10);
            btnLogin.Size = new System.Drawing.Size(100, 40);
            btnLogin.Style = UIStyle.Blue;
            btnLogin.FillColor = System.Drawing.Color.FromArgb(80, 160, 255);
            btnLogin.RectColor = System.Drawing.Color.FromArgb(80, 160, 255);
            btnLogin.ForeColor = System.Drawing.Color.White;
            
            UIButton btnRegister = new UIButton();
            btnRegister.Text = "注册";
            btnRegister.Font = new System.Drawing.Font("微软雅黑", 11);
            btnRegister.Location = new System.Drawing.Point(220, 10);
            btnRegister.Size = new System.Drawing.Size(100, 40);
            btnRegister.Style = UIStyle.Gray;
            btnRegister.FillColor = System.Drawing.Color.FromArgb(220, 220, 220);
            btnRegister.RectColor = System.Drawing.Color.FromArgb(180, 180, 180);
            btnRegister.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            
            // 添加控件
            inputPanel.Controls.Add(lblPhone);
            inputPanel.Controls.Add(txtPhone);
            inputPanel.Controls.Add(lblPwd);
            inputPanel.Controls.Add(txtPwd);
            
            buttonPanel.Controls.Add(btnLogin);
            buttonPanel.Controls.Add(btnRegister);
            
            mainPanel.Controls.Add(inputPanel);

            mainPanel.Controls.Add(lblTitle);
            
            mainPanel.Controls.Add(buttonPanel);
            
            this.Controls.Add(mainPanel);
            
            // 事件处理
            btnLogin.Click += (sender, e) =>
            {
                string phone = txtPhone.Text.Trim();
                string password = txtPwd.Text.Trim();
                
                if (string.IsNullOrEmpty(phone))
                {
                    UIMessageBox.ShowWarning("请输入手机号！");
                    return;
                }
                
                if (string.IsNullOrEmpty(password))
                {
                    UIMessageBox.ShowWarning("请输入密码！");
                    return;
                }
                
                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{11}$"))
                {
                    UIMessageBox.ShowWarning("手机号必须为11位数字！");
                    return;
                }
                
                string sql = "SELECT PhoneNo, UserName FROM Clients WHERE PhoneNo = :phone AND LoginPwd = :pwd";
                OracleParameter[] parameters = {
                    new OracleParameter(":phone", phone),
                    new OracleParameter(":pwd", password)
                };
                
                try
                {
                    DataTable dt = DatabaseService.ExecuteDataTable(sql, parameters);
                    if (dt.Rows.Count > 0)
                    {
                        CurrentUserPhone = dt.Rows[0]["PhoneNo"].ToString();
                        CurrentUserName = dt.Rows[0]["UserName"].ToString();
                        UIMessageBox.ShowSuccess("登录成功！");
                        
                        MainForm mainForm = new MainForm();
                        mainForm.Show();
                        this.Hide();
                    }
                    else
                    {
                        UIMessageBox.ShowError("手机号或密码错误！");
                    }
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError("登录失败：" + ex.Message);
                }
            };
            
            btnRegister.Click += (sender, e) =>
            {
                RegisterForm registerForm = new RegisterForm();
                registerForm.ShowDialog();
            };
            
            // 回车键登录
            txtPwd.KeyPress += (sender, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    btnLogin.PerformClick();
                }
            };
        }
        
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
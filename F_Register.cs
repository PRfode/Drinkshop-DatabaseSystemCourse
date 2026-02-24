using System;
using System.Data;
using System.Windows.Forms;
using Sunny.UI;
using Oracle.ManagedDataAccess.Client;

namespace DrinkShopSystem
{
    public partial class RegisterForm : UIForm
    {
        public RegisterForm()
        {
            this.Icon = new System.Drawing.Icon("fpc.ico");
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Text   = "用户注册";
            this.Size   = new Size(450, 640);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 主面板
            UIPanel mainPanel = new UIPanel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Padding = new Padding(20);
            mainPanel.FillColor = Color.White;

            // 标题
            UILabel lblTitle = new UILabel();
            lblTitle.Text = "新用户注册";
            lblTitle.Font = new Font("微软雅黑", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(80, 160, 255);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 50;

            // 表单面板（固定位置，无需滚动）
            UIPanel formPanel = new UIPanel();
            formPanel.Size = new Size(410, 400);
            formPanel.Location = new Point(20, 70); // 标题下方
            formPanel.FillColor = Color.Transparent;

            int y = 10;
            int fieldHeight = 70;
            const int x = 10;

            // --- 以下字段依次往下摆，与原来完全一致 ---
            // 手机号
            UILabel lblPhone = new UILabel();
            lblPhone.Text = "手机号";
            lblPhone.Font = new Font("微软雅黑", 11);
            lblPhone.Location = new Point(x, y);
            lblPhone.Size = new Size(100, 25);
            UITextBox txtPhone = new UITextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(390, 35),
                MaxLength = 11,
                Watermark = "请输入11位手机号"
            };
            y += fieldHeight;

            // 用户名
            UILabel lblName = new UILabel();
            lblName.Text = "用户名";
            lblName.Font = new Font("微软雅黑", 11);
            lblName.Location = new Point(x, y);
            lblName.Size = new Size(100, 25);
            UITextBox txtName = new UITextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(390, 35),
                Watermark = "请输入用户名"
            };
            y += fieldHeight;

            // 地址
            UILabel lblAddress = new UILabel();
            lblAddress.Text = "地址";
            lblAddress.Font = new Font("微软雅黑", 11);
            lblAddress.Location = new Point(x, y);
            lblAddress.Size = new Size(100, 25);
            UITextBox txtAddress = new UITextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(390, 35),
                Watermark = "请输入地址（可选）"
            };
            y += fieldHeight;

            // 密码
            UILabel lblPwd = new UILabel();
            lblPwd.Text = "密码";
            lblPwd.Font = new Font("微软雅黑", 11);
            lblPwd.Location = new Point(x, y);
            lblPwd.Size = new Size(100, 25);
            UITextBox txtPwd = new UITextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(390, 35),
                PasswordChar = '*',
                Watermark = "请输入密码"
            };
            y += fieldHeight;

            // 确认密码
            UILabel lblConfirmPwd = new UILabel();
            lblConfirmPwd.Text = "确认密码";
            lblConfirmPwd.Font = new Font("微软雅黑", 11);
            lblConfirmPwd.Location = new Point(x, y);
            lblConfirmPwd.Size = new Size(100, 25);
            UITextBox txtConfirmPwd = new UITextBox
            {
                Location = new Point(x, y + 25),
                Size = new Size(390, 35),
                PasswordChar = '*',
                Watermark = "请再次输入密码"
            };

            // 按钮区域
            UIPanel buttonPanel = new UIPanel();
            buttonPanel.Dock = DockStyle.Bottom;
            buttonPanel.Height = 80;
            buttonPanel.Padding = new Padding(0, 20, 0, 20);
            buttonPanel.FillColor = Color.Transparent;

            UIButton btnRegister = new UIButton
            {
                Text = "注册",
                Font = new Font("微软雅黑", 11),
                Size = new Size(120, 40),
                Location = new Point(50, 10),
                Style = UIStyle.Blue,
                FillColor = Color.FromArgb(80, 160, 255),
                ForeColor = Color.White
            };

            UIButton btnCancel = new UIButton
            {
                Text = "取消",
                Font = new Font("微软雅黑", 11),
                Size = new Size(120, 40),
                Location = new Point(250, 10),
                Style = UIStyle.Gray
            };

            // 组装控件
            formPanel.Controls.AddRange(new Control[] {
                lblPhone, txtPhone,
                lblName, txtName,
                lblAddress, txtAddress,
                lblPwd, txtPwd,
                lblConfirmPwd, txtConfirmPwd
            });

            buttonPanel.Controls.AddRange(new Control[] { btnRegister, btnCancel });

            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(formPanel);
            mainPanel.Controls.Add(buttonPanel);

            this.Controls.Add(mainPanel);
            
            // 事件处理
            btnRegister.Click += (sender, e) =>
            {
                string phone = txtPhone.Text.Trim();
                string name = txtName.Text.Trim();
                string address = txtAddress.Text.Trim();
                string pwd = txtPwd.Text.Trim();
                string confirmPwd = txtConfirmPwd.Text.Trim();
                
                // 验证输入
                if (string.IsNullOrEmpty(phone))
                {
                    UIMessageBox.ShowWarning("请输入手机号！");
                    return;
                }
                
                if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\d{11}$"))
                {
                    UIMessageBox.ShowWarning("手机号必须为11位数字！");
                    return;
                }
                
                if (string.IsNullOrEmpty(name))
                {
                    UIMessageBox.ShowWarning("请输入用户名！");
                    return;
                }
                
                if (string.IsNullOrEmpty(pwd))
                {
                    UIMessageBox.ShowWarning("请输入密码！");
                    return;
                }
                
                if (pwd.Length < 6)
                {
                    UIMessageBox.ShowWarning("密码长度不能少于6位！");
                    return;
                }
                
                if (pwd != confirmPwd)
                {
                    UIMessageBox.ShowWarning("两次输入的密码不一致！");
                    return;
                }
                
                // 检查手机号是否已注册
                string checkSql = "SELECT COUNT(*) FROM Clients WHERE PhoneNo = :phone";
                OracleParameter checkParam = new OracleParameter(":phone", phone);
                
                try
                {
                    object result = DatabaseService.ExecuteScalar(checkSql, checkParam);
                    if (Convert.ToInt32(result) > 0)
                    {
                        UIMessageBox.ShowWarning("该手机号已被注册！");
                        return;
                    }
                    
                    // 插入新用户
                    string insertSql = @"INSERT INTO Clients (PhoneNo, UserName, UserAddress, LoginPwd) 
                                        VALUES (:phone, :name, :address, :pwd)";
                    OracleParameter[] parameters = {
                        new OracleParameter(":phone", phone),
                        new OracleParameter(":name", name),
                        new OracleParameter(":address", address),
                        new OracleParameter(":pwd", pwd)
                    };
                    
                    int rows = DatabaseService.ExecuteNonQuery(insertSql, parameters);
                    if (rows > 0)
                    {
                        UIMessageBox.ShowSuccess("注册成功！请返回登录页面");
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError("注册失败：" + ex.Message);
                }
            };
            
            btnCancel.Click += (sender, e) =>
            {
                this.Close();
            };
            
            // 回车键注册
            txtConfirmPwd.KeyPress += (sender, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    btnRegister.PerformClick();
                }
            };
        }
    }
}
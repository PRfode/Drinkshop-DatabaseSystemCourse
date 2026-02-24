using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using Oracle.ManagedDataAccess.Client;

namespace DrinkShopSystem
{
    public partial class OrderDetailForm : UIForm
    {
        private int orderID;
        private decimal totalAmount;
        
        private UIDataGridView dgvDetails;
        private UILabel lblOrderInfo;
        private UILabel lblTotalAmount;
        
        public OrderDetailForm(int orderId, decimal totalAmount)
        {
            this.orderID = orderId;
            this.totalAmount = totalAmount;
            
            InitializeComponent();
            LoadOrderDetails();
        }
        
        private void InitializeComponent()
        {
            this.Text = $"订单详情 - 订单号: {orderID}";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            
            // 设置图标
            string iconPath = System.IO.Path.Combine(Application.StartupPath, "fpc.ico");
            if (System.IO.File.Exists(iconPath))
            {
                this.Icon = new Icon(iconPath);
            }
            
            // 主面板
            UIPanel mainPanel = new UIPanel();
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.FillColor = Color.White;
            mainPanel.Padding = new Padding(20);
            
            // 订单信息标签
            lblOrderInfo = new UILabel();
            lblOrderInfo.Text = $"订单号: {orderID}";
            lblOrderInfo.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            lblOrderInfo.ForeColor = Color.FromArgb(80, 80, 80);
            lblOrderInfo.Location = new Point(20, 20);
            lblOrderInfo.Size = new Size(400, 30);
            lblOrderInfo.TextAlign = ContentAlignment.MiddleLeft;
            
            // 订单详情表格
            dgvDetails = new UIDataGridView();
            dgvDetails.Location = new Point(20, 70);
            dgvDetails.Size = new Size(640, 300);
            dgvDetails.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AllowUserToDeleteRows = false;
            dgvDetails.AllowUserToResizeRows = false;
            dgvDetails.AllowUserToResizeColumns = false;
            dgvDetails.ReadOnly = true;
            dgvDetails.RowHeadersVisible = false;
            dgvDetails.BackgroundColor = Color.White;
            dgvDetails.BorderStyle = BorderStyle.None;
            dgvDetails.GridColor = Color.FromArgb(240, 240, 240);
            dgvDetails.Font = new Font("微软雅黑", 10);
            
            // 设置表格样式
            dgvDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvDetails.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 11, FontStyle.Bold);
            dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetails.ColumnHeadersHeight = 40;
            dgvDetails.RowTemplate.Height = 35;
            
            // 底部面板
            UIPanel bottomPanel = new UIPanel();
            bottomPanel.Location = new Point(20, 390);
            bottomPanel.Size = new Size(640, 60);
            bottomPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bottomPanel.FillColor = Color.FromArgb(245, 245, 245);
            bottomPanel.RectColor = Color.FromArgb(220, 220, 220);
            bottomPanel.Radius = 5;
            
            // 总金额标签
            lblTotalAmount = new UILabel();
            lblTotalAmount.Text = $"订单总金额: {totalAmount:0.00} 元";
            lblTotalAmount.Font = new Font("微软雅黑", 12, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(220, 60, 60);
            lblTotalAmount.Location = new Point(20, 15);
            lblTotalAmount.Size = new Size(300, 30);
            lblTotalAmount.TextAlign = ContentAlignment.MiddleLeft;
            
            // 关闭按钮
            UIButton btnClose = new UIButton();
            btnClose.Text = "关闭";
            btnClose.Font = new Font("微软雅黑", 11);
            btnClose.Location = new Point(520, 15);
            btnClose.Size = new Size(100, 30);
            btnClose.Style = UIStyle.Gray;
            btnClose.Click += (s, e) => this.Close();
            
            bottomPanel.Controls.Add(lblTotalAmount);
            bottomPanel.Controls.Add(btnClose);
            
            mainPanel.Controls.Add(lblOrderInfo);
            mainPanel.Controls.Add(dgvDetails);
            mainPanel.Controls.Add(bottomPanel);
            
            this.Controls.Add(mainPanel);
        }
        
        private void LoadOrderDetails()
        {
            try
            {
                string sql = @"SELECT 
                                d.DrinkID AS 饮品ID,
                                d.DrinkName AS 饮品名称,
                                i.Quantity AS 购买数量,
                                i.HisPrice AS 购买单价,
                                (i.Quantity * i.HisPrice) AS 小计金额
                            FROM Includes i
                            INNER JOIN Drinks d ON i.DrinkID = d.DrinkID
                            WHERE i.OrderID = :orderID
                            ORDER BY d.DrinkID";
                OracleParameter param = new OracleParameter(":orderID", orderID);
                DataTable details = DatabaseService.ExecuteDataTable(sql, param);
                
                dgvDetails.DataSource = details;
                
                if (details.Rows.Count > 0)
                {
                    // 调整列宽
                    dgvDetails.Columns["饮品ID"].Width = 80;
                    dgvDetails.Columns["饮品名称"].Width = 200;
                    dgvDetails.Columns["购买数量"].Width = 100;
                    dgvDetails.Columns["购买单价"].Width = 100;
                    dgvDetails.Columns["小计金额"].Width = 120;
                    
                    // 设置数字格式
                    dgvDetails.Columns["购买单价"].DefaultCellStyle.Format = "0.00";
                    dgvDetails.Columns["小计金额"].DefaultCellStyle.Format = "0.00";
                    
                    // 对齐方式
                    dgvDetails.Columns["饮品ID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetails.Columns["购买数量"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetails.Columns["购买单价"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetails.Columns["小计金额"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    
                    // 计算并验证总金额
                    decimal calculatedTotal = 0;
                    foreach (DataRow row in details.Rows)
                    {
                        calculatedTotal += Convert.ToDecimal(row["小计金额"]);
                    }
                    
                    // 验证数据库中的总金额与计算出的总金额是否一致
                    if (Math.Abs(calculatedTotal - totalAmount) > 0.01m)
                    {
                        lblTotalAmount.Text += $" (计算: {calculatedTotal:0.00} 元)";
                        lblTotalAmount.ForeColor = Color.Orange;
                    }
                }
                else
                {
                    // 如果没有找到详情，显示提示信息
                    dgvDetails.DataSource = null;
                    dgvDetails.Rows.Clear();
                    dgvDetails.Columns.Clear();
                    
                    // 添加一行提示信息
                    dgvDetails.Columns.Add("提示", "提示");
                    dgvDetails.Rows.Add("未找到订单详情信息");
                    dgvDetails.Columns["提示"].Width = 600;
                    dgvDetails.Columns["提示"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetails.Columns["提示"].DefaultCellStyle.Font = new Font("微软雅黑", 11, FontStyle.Italic);
                    dgvDetails.Columns["提示"].DefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
                }
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError($"加载订单详情失败：{ex.Message}");
                this.Close();
            }
        }
    }
}
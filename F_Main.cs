using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Sunny.UI;
using Oracle.ManagedDataAccess.Client;

namespace DrinkShopSystem
{
    public partial class MainForm : UIForm
    {
        // 常量定义
        private const int MAX_ITEMS_PER_ROW = 4;
        private const int ITEM_WIDTH = 180;
        private const int ITEM_HEIGHT = 200;
        
        // 数据存储
        private List<CartItem> shoppingCart = new List<CartItem>();
        private DataTable drinksData = new DataTable();
        private DataTable historyOrdersData = new DataTable();
        
        // 当前选中的饮品ID
        private int? selectedDrinkID = null;
        
        // 控件成员变量
        private UITabControl tabControl;
        private FlowLayoutPanel flowLayoutDrinks;
        private UILabel lblCartInfo;
        private UITextBox txtQuantity;
        private UIComboBox cboType;
        private UIButton btnMinus;
        private UIButton btnPlus;
        private UIButton btnAddToCart; // 添加为成员变量
        private UIDataGridView dgvCart;
        private UILabel lblTotal;
        private UIDataGridView dgvOrders;
        private UIButton btnRefreshOrders;
        
        // 饮品项控件缓存
        private Dictionary<int, UIPanel> drinkItemPanels = new Dictionary<int, UIPanel>();
        
        public MainForm()
        {
            string iconPath = Path.Combine(Application.StartupPath, "fpc.ico");
            if (File.Exists(iconPath))
            {
                Console.WriteLine("set icon");
                this.Icon = new System.Drawing.Icon("fpc.ico");
            }
            InitializeComponent();

            this.Shown += (sender, e) =>
            {
                // 延迟一小段时间确保UI完全加载
                System.Threading.Thread.Sleep(50);
                
                // 强制刷新饮品网格
                if (flowLayoutDrinks != null)
                {
                    flowLayoutDrinks.Refresh();
                    flowLayoutDrinks.Invalidate();
                    
                    // 刷新所有饮品面板
                    foreach (Control control in flowLayoutDrinks.Controls)
                    {
                        if (control is UIPanel panel)
                        {
                            panel.Refresh();
                            panel.Invalidate();
                        }
                    }
                }
            };

            InitializeDrinksGrid();
            LoadCart();
        }
        
        private void InitializeComponent()
        {
            this.Text = $"饮品店点餐系统 - 欢迎您，{LoginForm.CurrentUserName}";
            this.Size = new System.Drawing.Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // 创建 TabControl
            tabControl = new UITabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.FillColor = Color.White;
            tabControl.SelectedIndex = 0;
            tabControl.TabSelectedForeColor = Color.FromArgb(80, 160, 255);
            
            // 饮品菜单与点单 Tab
            TabPage tabMenu = new TabPage();
            tabMenu.Text = "饮品菜单";
            tabMenu.Controls.Add(CreateMenuPanel());
            
            // 购物车 Tab
            TabPage tabCart = new TabPage();
            tabCart.Text = "购物车";
            tabCart.Controls.Add(CreateCartPanel());
            
            // 历史订单 Tab
            TabPage tabOrders = new TabPage();
            tabOrders.Text = "历史订单";
            tabOrders.Controls.Add(CreateOrdersPanel());
            
            tabControl.TabPages.Add(tabMenu);
            tabControl.TabPages.Add(tabCart);
            tabControl.TabPages.Add(tabOrders);
            
            this.Controls.Add(tabControl);
            
            // 添加 Tab 切换事件
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
        }
        
        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab != null)
            {
                switch (tabControl.SelectedTab.Text)
                {
                    case "饮品菜单":
                        InitializeDrinksGrid();
                        foreach (UIPanel panel in drinkItemPanels.Values)
                        {
                            panel.Refresh();
                            panel.Invalidate();
                        }
                        break;
                    case "购物车":
                        LoadCart();
                        break;
                    case "历史订单":
                        LoadHistoryOrders();
                        break;
                }
            }
        }
        
        private Panel CreateMenuPanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.White;
            
            // // 顶部控制面板
            UIPanel topPanel = new UIPanel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 50;
            topPanel.FillColor = Color.FromArgb(245, 245, 245);
            topPanel.RectColor = Color.FromArgb(220, 220, 220);
            topPanel.Padding = new Padding(20, 10, 20, 10);
            
            // 顶部控制面板 - 使用固定位置而不是 Dock
            // UIPanel topPanel = new UIPanel();
            // topPanel.Location = new Point(10, 10);  // 使用固定位置
            // topPanel.Size = new Size(panel.ClientSize.Width - 20, 50);  // 计算宽度
            // topPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;  // 锚定
            // topPanel.FillColor = Color.FromArgb(245, 245, 245);
            // topPanel.RectColor = Color.FromArgb(220, 220, 220);
            // topPanel.Padding = new Padding(20, 10, 20, 10);
            
            // 筛选标签
            UILabel lblFilter = new UILabel();
            lblFilter.Text = "饮品类型：";
            lblFilter.Font = new Font("微软雅黑", 11);
            lblFilter.ForeColor = Color.FromArgb(80, 80, 80);
            lblFilter.Location = new Point(20, 10);
            lblFilter.Size = new Size(80, 30);
            lblFilter.TextAlign = ContentAlignment.MiddleLeft;
            lblFilter.BackColor = Color.FromArgb(0, 0, 0, 0);
            
            // 类型下拉框
            cboType = new UIComboBox();
            cboType.Font = new Font("微软雅黑", 11);
            cboType.Location = new Point(110, 10);
            cboType.Size = new Size(150, 30);
            cboType.Items.Add("全部");
            cboType.SelectedIndex = 0;
            cboType.StyleCustomMode = true;
            cboType.FillColor = Color.White;
            cboType.RectColor = Color.FromArgb(200, 200, 200);
            
            // 筛选按钮
            UIButton btnFilter = new UIButton();
            btnFilter.Text = "筛选";
            btnFilter.Font = new Font("微软雅黑", 11);
            btnFilter.Location = new Point(270, 10);
            btnFilter.Size = new Size(80, 30);
            btnFilter.Style = UIStyle.Blue;
            btnFilter.FillColor = Color.FromArgb(80, 160, 255);
            btnFilter.RectColor = Color.FromArgb(80, 160, 255);
            btnFilter.ForeColor = Color.White;
            
            // 购物车信息标签
            lblCartInfo = new UILabel();
            lblCartInfo.Font = new Font("微软雅黑", 11, FontStyle.Bold);
            lblCartInfo.ForeColor = Color.FromArgb(80, 160, 255);
            lblCartInfo.Location = new Point(370, 10);
            lblCartInfo.Size = new Size(200, 30);
            lblCartInfo.Text = "购物车：0件商品";
            lblCartInfo.TextAlign = ContentAlignment.MiddleLeft;
            lblCartInfo.BackColor = Color.FromArgb(0, 0, 0, 0);
            
            topPanel.Controls.Add(lblFilter);
            topPanel.Controls.Add(cboType);
            topPanel.Controls.Add(btnFilter);
            topPanel.Controls.Add(lblCartInfo);
            
            // 饮品网格容器    
            UIPanel gridContainer = new UIPanel();
            gridContainer.Dock = DockStyle.Fill;
            gridContainer.Padding = new Padding(0);
            gridContainer.Location = new Point(0, 50);
            // gridContainer.Padding = new Padding(20, 10, 20, 0);  // 添加上边距10px
            gridContainer.FillColor = Color.LightGray;

            // UIPanel gridContainer = new UIPanel();
            // gridContainer.Location = new Point(10, 70);  // topPanel底部+10px间隙
            // gridContainer.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            // gridContainer.Size = new Size(panel.Width - 20, panel.Height - 190);  // 留出顶部和底部空间
            // gridContainer.Padding = new Padding(20,20,20,20);
            // gridContainer.FillColor = Color.LightGray;
            
            // // 滚动面板
            // UIScrollBar scrollBar = new UIScrollBar();
            // scrollBar.Dock = DockStyle.Right;
            // scrollBar.Width = 10;
            
            // 流式布局面板
            flowLayoutDrinks = new FlowLayoutPanel();
            flowLayoutDrinks.Dock = DockStyle.Fill;
            flowLayoutDrinks.AutoScroll = true;
            flowLayoutDrinks.BackColor = Color.White;
            flowLayoutDrinks.Padding = new Padding(10);
            
            gridContainer.Controls.Add(flowLayoutDrinks);
            // gridContainer.Controls.Add(scrollBar);
            
            // 底部控制面板
            UIPanel bottomPanel = new UIPanel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 80;
            bottomPanel.FillColor = Color.FromArgb(245, 245, 245);
            bottomPanel.RectColor = Color.FromArgb(220, 220, 220);
            bottomPanel.Padding = new Padding(20, 15, 20, 15);
            // UIPanel bottomPanel = new UIPanel();
            // bottomPanel.Location = new Point(10, panel.ClientSize.Height - 90);  // 底部留出空间
            // bottomPanel.Size = new Size(panel.ClientSize.Width - 20, 80);
            // bottomPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // bottomPanel.FillColor = Color.FromArgb(245, 245, 245);
            // bottomPanel.RectColor = Color.FromArgb(220, 220, 220);
            // bottomPanel.Padding = new Padding(20, 15, 20, 15);
            
            // 数量标签
            UILabel lblQuantity = new UILabel();
            lblQuantity.Text = "数量：";
            lblQuantity.Font = new Font("微软雅黑", 11);
            lblQuantity.ForeColor = Color.FromArgb(80, 80, 80);
            lblQuantity.Location = new Point(20, 20);
            lblQuantity.Size = new Size(60, 35);
            lblQuantity.TextAlign = ContentAlignment.MiddleLeft;
            lblQuantity.BackColor = Color.FromArgb(0, 0, 0, 0);
            
            // 减号按钮
            btnMinus = new UIButton();
            btnMinus.Text = "-";
            btnMinus.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            btnMinus.Location = new Point(90, 20);
            btnMinus.Size = new Size(40, 35);
            btnMinus.Style = UIStyle.Gray;
            btnMinus.FillColor = Color.FromArgb(220, 220, 220);
            btnMinus.RectColor = Color.FromArgb(180, 180, 180);
            btnMinus.ForeColor = Color.FromArgb(80, 80, 80);
            btnMinus.Enabled = false;
            
            // 数量文本框
            txtQuantity = new UITextBox();
            txtQuantity.Font = new Font("微软雅黑", 11);
            txtQuantity.Location = new Point(135, 20);
            txtQuantity.Size = new Size(80, 35);
            txtQuantity.Text = "0";
            txtQuantity.TextAlignment = ContentAlignment.TopCenter;
            txtQuantity.ReadOnly = true;
            txtQuantity.Type = UITextBox.UIEditType.Integer;   // 只允许整数
            txtQuantity.StyleCustomMode = true;
            txtQuantity.FillColor = Color.White;
            txtQuantity.RectColor = Color.FromArgb(200, 200, 200);
            
            // 加号按钮
            btnPlus = new UIButton();
            btnPlus.Text = "+";
            btnPlus.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            btnPlus.Location = new Point(220, 20);
            btnPlus.Size = new Size(40, 35);
            btnPlus.Style = UIStyle.Gray;
            btnPlus.FillColor = Color.FromArgb(220, 220, 220);
            btnPlus.RectColor = Color.FromArgb(180, 180, 180);
            btnPlus.ForeColor = Color.FromArgb(80, 80, 80);
            btnPlus.Enabled = false;
            
            // 加入购物车按钮 - 使用成员变量
            btnAddToCart = new UIButton();
            btnAddToCart.Text = "加入购物车";
            btnAddToCart.Font = new Font("微软雅黑", 11);
            btnAddToCart.Location = new Point(280, 20);
            btnAddToCart.Size = new Size(120, 35);
            btnAddToCart.Style = UIStyle.Green;
            btnAddToCart.FillColor = Color.FromArgb(100, 200, 100);
            btnAddToCart.RectColor = Color.FromArgb(80, 180, 80);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Enabled = false;
            
            // 去结算按钮
            UIButton btnGoToCart = new UIButton();
            btnGoToCart.Text = "去结算";
            btnGoToCart.Font = new Font("微软雅黑", 11);
            btnGoToCart.Location = new Point(420, 20);
            btnGoToCart.Size = new Size(100, 35);
            btnGoToCart.Style = UIStyle.Blue;
            btnGoToCart.FillColor = Color.FromArgb(80, 160, 255);
            btnGoToCart.RectColor = Color.FromArgb(60, 140, 235);
            btnGoToCart.ForeColor = Color.White;
            
            bottomPanel.Controls.Add(lblQuantity);
            bottomPanel.Controls.Add(btnMinus);
            bottomPanel.Controls.Add(txtQuantity);
            bottomPanel.Controls.Add(btnPlus);
            bottomPanel.Controls.Add(btnAddToCart);
            bottomPanel.Controls.Add(btnGoToCart);
            
            // 组装主面板
            panel.Controls.Add(gridContainer);
            panel.Controls.Add(bottomPanel);
            panel.Controls.Add(topPanel);
            
            
            
            
            // 事件处理
            btnFilter.Click += (sender, e) =>
            {
                string type = cboType.SelectedItem?.ToString();
                FilterDrinks(type);
            };
            
            btnMinus.Click += (sender, e) =>
            {
                if (int.TryParse(txtQuantity.Text, out int quantity) && quantity > 0)
                {
                    txtQuantity.Text = (quantity - 1).ToString();
                }
            };
            
            btnPlus.Click += (sender, e) =>
            {
                if (int.TryParse(txtQuantity.Text, out int quantity) && selectedDrinkID.HasValue)
                {
                    // 获取当前选中饮品的库存
                    DataRow[] rows = drinksData.Select($"DrinkID = {selectedDrinkID.Value}");
                    if (rows.Length > 0)
                    {
                        int stock = Convert.ToInt32(rows[0]["Stock"]);
                        // 获取购物车中已有的数量
                        int cartQuantity = shoppingCart.Where(item => item.DrinkID == selectedDrinkID.Value)
                                                      .Sum(item => item.Quantity);
                        
                        if (quantity + cartQuantity < stock)
                        {
                            txtQuantity.Text = (quantity + 1).ToString();
                        }
                        else
                        {
                            UIMessageBox.ShowWarning($"不能超过库存限制！当前库存：{stock}");
                        }
                    }
                }
            };

            // 输入不得为负数或超限
            txtQuantity.TextChanged += (s, e) =>
            {
                if (!selectedDrinkID.HasValue) return;
                
                DataRow[] rows = drinksData.Select($"DrinkID = {selectedDrinkID.Value}");
                if (rows.Length == 0) return;
                
                DataRow row = rows[0];
                int drinkID = Convert.ToInt32(row["DrinkID"]);
                string drinkName = row["DrinkName"].ToString();
                string drinkType = row["DrinkType"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);
                int stock = Convert.ToInt32(row["Stock"]);

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    txtQuantity.Text = "0";
                    return;
                }

                // 检查购物车中已有数量
                int cartQuantity = shoppingCart.Where(item => item.DrinkID == drinkID)
                                              .Sum(item => item.Quantity);
                
                if (quantity + cartQuantity > stock)
                {
                    txtQuantity.Text = (stock - cartQuantity).ToString();
                    txtQuantity.SelectionStart = txtQuantity.Text.Length;   // 光标置后
                }
            };
            
            btnAddToCart.Click += (sender, e) =>
            {
                if (!selectedDrinkID.HasValue) return;
                
                DataRow[] rows = drinksData.Select($"DrinkID = {selectedDrinkID.Value}");
                if (rows.Length == 0) return;
                
                DataRow row = rows[0];
                int drinkID = Convert.ToInt32(row["DrinkID"]);
                string drinkName = row["DrinkName"].ToString();
                string drinkType = row["DrinkType"].ToString();
                decimal price = Convert.ToDecimal(row["Price"]);
                int stock = Convert.ToInt32(row["Stock"]);
                
                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    UIMessageBox.ShowWarning("请输入有效的数量！");
                    return;
                }
                
                // 检查购物车中已有数量
                int cartQuantity = shoppingCart.Where(item => item.DrinkID == drinkID)
                                              .Sum(item => item.Quantity);
                
                if (quantity + cartQuantity > stock)
                {
                    UIMessageBox.ShowWarning($"库存不足！当前库存：{stock}，购物车已有：{cartQuantity}");
                    return;
                }
                
                try
                {
                    addToShoppingCart(drinkID, quantity, drinkName, drinkType, price, stock);
                    LoadCart();
                    lblCartInfo.Text = $"购物车：{shoppingCart.Sum(item => item.Quantity)}件商品";
                    UIMessageBox.ShowSuccess($"已添加 {drinkName} x{quantity} 到购物车");
                    
                    // 重置选中状态
                    ResetDrinkSelection();
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError($"添加失败: {ex.Message}");
                }
            };
            
            btnGoToCart.Click += (sender, e) =>
            {
                tabControl.SelectedIndex = 1; // 切换到购物车Tab
            };
            
            // 加载饮品类型到下拉框
            LoadDrinkTypes(cboType);
            
            return panel;
        }
        
        private void InitializeDrinksGrid()
        {
            flowLayoutDrinks.Controls.Clear();
            drinkItemPanels.Clear();
            
            string sql = @"SELECT DrinkID, DrinkName, DrinkType, Price, Stock 
                        FROM Drinks 
                        ORDER BY DrinkID";
            drinksData = DatabaseService.ExecuteDataTable(sql);
            
            // 先创建所有面板但不立即添加到布局
            List<UIPanel> panels = new List<UIPanel>();
            
            DataView dv = drinksData.DefaultView;
            dv.Sort = "DrinkID";
            
            foreach (DataRowView rowView in dv)
            {
                DataRow row = rowView.Row;
                UIPanel itemPanel = CreateDrinkItemPanel(row);
                panels.Add(itemPanel);
                
                int drinkID = Convert.ToInt32(row["DrinkID"]);
                drinkItemPanels[drinkID] = itemPanel;
            }
            
            // 一次性添加所有面板
            flowLayoutDrinks.SuspendLayout();
            foreach (UIPanel panel in panels)
            {
                flowLayoutDrinks.Controls.Add(panel);
            }
            flowLayoutDrinks.ResumeLayout(true);
            
            // 确保没有选中状态
            selectedDrinkID = null;
            
            // 更新购物车信息
            if (lblCartInfo != null)
            {
                lblCartInfo.Text = $"购物车：{shoppingCart.Sum(item => item.Quantity)}件商品";
            }
            
            // 重置底部控制面板状态
            ResetDrinkSelection();
            
            // 强制刷新整个流式布局面板
            flowLayoutDrinks.Refresh();
            flowLayoutDrinks.Invalidate();
        }
        
        private UIPanel CreateDrinkItemPanel(DataRow drink)
        {
            int drinkID = Convert.ToInt32(drink["DrinkID"]);
            string drinkName = drink["DrinkName"].ToString();
            string drinkType = drink["DrinkType"].ToString();
            decimal price = Convert.ToDecimal(drink["Price"]);
            int stock = Convert.ToInt32(drink["Stock"]);
            
            UIPanel panel = new UIPanel();
            panel.Style = UIStyle.Custom; // 添加这一行，强制使用自定义样式
            panel.Size = new Size(ITEM_WIDTH, ITEM_HEIGHT);
            panel.Margin = new Padding(15);
            panel.Radius = 10;
            panel.FillColor = Color.White;
            panel.RectColor = Color.FromArgb(220, 220, 220);
            panel.Tag = drinkID;
            
            // 设置库存不足的样式
            // if (stock == 0)
            // {
            //     panel.FillColor = Color.FromArgb(250, 250, 250);
            //     panel.RectColor = Color.FromArgb(200, 200, 200);
            // }
            // 明确设置填充色和边框色
            panel.FillColor = stock == 0 ? Color.FromArgb(250, 250, 250) : Color.White;
            panel.RectColor = Color.FromArgb(220, 220, 220); // 默认灰色边框
            // 添加这一行，强制立即应用样式
            panel.StyleCustomMode = true;
            panel.Refresh();

            // 饮品ID标签
            UILabel lblID = new UILabel();
            lblID.Text = $"#{drinkID:D3}";
            lblID.Font = new Font("微软雅黑", 9);
            lblID.ForeColor = Color.FromArgb(150, 150, 150);
            lblID.BackColor = Color.FromArgb(0, 0, 0, 0);
            lblID.Location = new Point(10, 10);
            lblID.Size = new Size(80, 20);
            lblID.Style = UIStyle.Custom;
            
            // 饮品名称标签
            UILabel lblName = new UILabel();
            lblName.Text = drinkName;
            lblName.Font = new Font("微软雅黑", 12, FontStyle.Bold);
            lblName.Location = new Point(10, 35);
            lblName.Size = new Size(ITEM_WIDTH - 20, 50);
            lblName.ForeColor = stock == 0 ? Color.Goldenrod : Color.FromArgb(60, 60, 60);
            lblName.BackColor = Color.FromArgb(0, 0, 0, 0);
            lblName.Style = UIStyle.Custom;

            // 类型标签
            UILabel lblType = new UILabel();
            lblType.Text = drinkType;
            lblType.Font = new Font("微软雅黑", 9);
            lblType.ForeColor = Color.FromArgb(120, 120, 120);
            lblType.BackColor = Color.FromArgb(0, 0, 0, 0);
            lblType.Location = new Point(10, 90);
            lblType.Size = new Size(ITEM_WIDTH - 20, 20);
            lblType.Style = UIStyle.Custom;
            
            // 价格标签 - 始终设置颜色，库存为0时使用灰色
            UILabel lblPrice = new UILabel();
            lblPrice.Style = UIStyle.Custom; // 添加这一行
            lblPrice.Text = $"￥{price:0.00}";
            lblPrice.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            lblPrice.ForeColor = stock == 0 ? Color.FromArgb(150, 150, 150) : Color.FromArgb(220, 60, 60);
            lblPrice.BackColor = Color.FromArgb(0, 0, 0, 0);
            lblPrice.Location = new Point(10, 115);
            lblPrice.Size = new Size(ITEM_WIDTH - 20, 30);
            
            // 库存标签
            UILabel lblStock = new UILabel();
            lblStock.Text = stock == 0 ? "售罄" : $"库存: {stock}";
            lblStock.Font = new Font("微软雅黑", 10);
            lblStock.ForeColor = stock == 0 ? Color.Red : Color.FromArgb(80, 160, 255);
            lblStock.Location = new Point(10, 150);
            lblStock.Size = new Size(ITEM_WIDTH - 20, 25);
            lblStock.BackColor = Color.FromArgb(0, 0, 0, 0);
            lblStock.Style = UIStyle.Custom;
            
            
            // // 分隔线
            // UIPanel separator = new UIPanel();
            // separator.FillColor = Color.FromArgb(240, 240, 240);
            // separator.RectColor = Color.Transparent;
            // separator.Location = new Point(10, 160);
            // separator.Size = new Size(ITEM_WIDTH - 20, 1);
            
            // 选中状态指示器 - 修复：不要添加到面板中，只在选中时改变边框颜色
            // 我们不添加额外的指示器面板，而是直接改变边框颜色
            panel.Controls.Add(lblStock);
            panel.Controls.Add(lblID);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblType);
            panel.Controls.Add(lblPrice);
            // panel.Controls.Add(lblStock);
            // panel.Controls.Add(separator);
            
            // 添加点击事件（仅当有库存时）
            if (stock > 0)
            {
                panel.Cursor = Cursors.Hand;
                panel.Click += (sender, e) =>
                {
                    HandleDrinkItemClick(drinkID);
                };
                
                // 使所有子控件也响应点击
                foreach (Control control in panel.Controls)
                {
                    control.Cursor = Cursors.Hand;
                    control.Click += (sender, e) =>
                    {
                        HandleDrinkItemClick(drinkID);
                    };
                }
            }
            else
            {
                panel.Cursor = Cursors.No;
                foreach (Control control in panel.Controls)
                {
                    control.Cursor = Cursors.No;
                }
            }
            
            return panel;
        }
        
        private void HandleDrinkItemClick(int drinkID)
        {
            // 如果点击的是已选中的商品，则取消选择
            if (selectedDrinkID == drinkID)
            {
                ResetDrinkSelection();
                return;
            }
            
            // 取消之前的选择
            if (selectedDrinkID.HasValue && drinkItemPanels.ContainsKey(selectedDrinkID.Value))
            {
                UIPanel prevPanel = drinkItemPanels[selectedDrinkID.Value];
                prevPanel.RectColor = Color.FromArgb(220, 220, 220); // 恢复灰色边框
                prevPanel.Radius = 10; // 保持圆角
            }

            // ppppppppp
            txtQuantity.ReadOnly = false;
            
            // 设置新的选择
            selectedDrinkID = drinkID;
            if (drinkItemPanels.ContainsKey(drinkID))
            {
                UIPanel panel = drinkItemPanels[drinkID];
                panel.RectColor = Color.FromArgb(80, 160, 255); // 蓝色边框表示选中
                panel.Radius = 10;
                
                // 启用数量控制
                btnMinus.Enabled = true;
                btnPlus.Enabled = true;
                
                // 设置默认数量为1
                txtQuantity.Text = "1";
                
                // 启用加入购物车按钮
                btnAddToCart.Enabled = true;
            }
        }
        
        private void ResetDrinkSelection()
        {
            // 重置之前选中的面板
            if (selectedDrinkID.HasValue && drinkItemPanels.ContainsKey(selectedDrinkID.Value))
            {
                UIPanel panel = drinkItemPanels[selectedDrinkID.Value];
                panel.RectColor = Color.FromArgb(220, 220, 220); // 灰色边框
                panel.FillColor = panel.Tag is int drinkID && 
                                drinkItemPanels.ContainsKey(drinkID) ? 
                                (drinksData.Select($"DrinkID = {drinkID}").FirstOrDefault()?["Stock"] is int stock && stock == 0 ? 
                                Color.FromArgb(250, 250, 250) : Color.White) : Color.White;
                panel.Refresh();
            }
            
            selectedDrinkID = null;
            txtQuantity.Text = "0";
            txtQuantity.ReadOnly = true;
            btnMinus.Enabled = false;
            btnPlus.Enabled = false;
            btnAddToCart.Enabled = false;
        }
        
        private void FilterDrinks(string type)
        {
            flowLayoutDrinks.Controls.Clear();
            drinkItemPanels.Clear();
            
            DataView dv = drinksData.DefaultView;
            if (type == "全部" || string.IsNullOrEmpty(type))
            {
                dv.RowFilter = "";
            }
            else
            {
                dv.RowFilter = $"DrinkType = '{type}'";
            }
            
            dv.Sort = "DrinkID";
            
            foreach (DataRowView rowView in dv)
            {
                DataRow row = rowView.Row;
                UIPanel itemPanel = CreateDrinkItemPanel(row);
                flowLayoutDrinks.Controls.Add(itemPanel);
                
                int drinkID = Convert.ToInt32(row["DrinkID"]);
                drinkItemPanels[drinkID] = itemPanel;
            }
            
            // 重置选择
            ResetDrinkSelection();
        }
        
        private Panel CreateCartPanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.White;
            
            // 标题
            UILabel lblTitle = new UILabel();
            lblTitle.Text = "我的购物车";
            lblTitle.Font = new Font("微软雅黑", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 50;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Padding = new Padding(20, 0, 0, 0);
    //             UILabel lblTitle = new UILabel();
    // lblTitle.Text = "我的购物车";
    // lblTitle.Font = new Font("微软雅黑", 16, FontStyle.Bold);
    // lblTitle.ForeColor = Color.FromArgb(80, 80, 80);
    // lblTitle.Location = new Point(20, 10);
    // lblTitle.Size = new Size(200, 40);
    // lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            
            // 数据网格
            dgvCart = new UIDataGridView();
            dgvCart.Dock = DockStyle.Fill;
            
    //             dgvCart = new UIDataGridView();
    // dgvCart.Location = new Point(10, 60);  // 标题下方
    // dgvCart.Size = new Size(panel.ClientSize.Width - 20, 120);  // 计算高度
    // dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AllowUserToResizeColumns = false;
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.GridColor = Color.FromArgb(240, 240, 240);
            // dgvCart.Location = new Point(0, 60);
            dgvCart.Font = new Font("微软雅黑", 10);
            
            // 设置DataGridView样式
            dgvCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvCart.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 11, FontStyle.Bold);
            dgvCart.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvCart.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCart.ColumnHeadersHeight = 40;
            dgvCart.RowTemplate.Height = 40;
            
            // 底部面板
            UIPanel bottomPanel = new UIPanel();
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Height = 100;
    //             UIPanel bottomPanel = new UIPanel();
    // bottomPanel.Location = new Point(10, panel.ClientSize.Height - 110);
    // bottomPanel.Size = new Size(panel.ClientSize.Width - 20, 100);
    // bottomPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            bottomPanel.FillColor = Color.FromArgb(245, 245, 245);
            bottomPanel.RectColor = Color.FromArgb(220, 220, 220);
            bottomPanel.Padding = new Padding(20);
            
            // 总金额标签
            lblTotal = new UILabel();
            lblTotal.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(220, 60, 60);
            lblTotal.Location = new Point(20, 30);
            lblTotal.Size = new Size(200, 40);
            lblTotal.Text = "总金额：0.00元";
            lblTotal.TextAlign = ContentAlignment.MiddleLeft;
            lblTotal.BackColor = Color.FromArgb(0,0,0,0);
            
            // 清空购物车按钮
            UIButton btnClearCart = new UIButton();
            btnClearCart.Text = "清空购物车";
            btnClearCart.Font = new Font("微软雅黑", 11);
            btnClearCart.Location = new Point(600, 35);
            btnClearCart.Size = new Size(120, 40);
            btnClearCart.Style = UIStyle.Gray;
            btnClearCart.FillColor = Color.FromArgb(220, 220, 220);
            btnClearCart.RectColor = Color.FromArgb(180, 180, 180);
            btnClearCart.ForeColor = Color.FromArgb(80, 80, 80);
            
            // 结算按钮
            UIButton btnBuy = new UIButton();
            btnBuy.Text = "下单结算";
            btnBuy.Font = new Font("微软雅黑", 11);
            btnBuy.Location = new Point(750, 35);
            btnBuy.Size = new Size(120, 40);
            btnBuy.Style = UIStyle.Green;
            btnBuy.FillColor = Color.FromArgb(100, 200, 100);
            btnBuy.RectColor = Color.FromArgb(80, 180, 80);
            btnBuy.ForeColor = Color.White;
            
            bottomPanel.Controls.Add(lblTotal);
            bottomPanel.Controls.Add(btnClearCart);
            bottomPanel.Controls.Add(btnBuy);
            
            panel.Controls.Add(dgvCart);

            panel.Controls.Add(lblTitle);
            
            panel.Controls.Add(bottomPanel);
            
            // 事件处理
            btnClearCart.Click += (sender, e) =>
            {
                if (shoppingCart.Count > 0)
                {
                    if (UIMessageBox.Show("确定要清空购物车吗？", "确认", 
                        UIStyle.Blue, UIMessageBoxButtons.OKCancel))
                    {
                        shoppingCart.Clear();
                        LoadCart();
                        UIMessageBox.ShowSuccess("已清空购物车");
                        
                        // 更新购物车信息标签
                        if (lblCartInfo != null)
                        {
                            lblCartInfo.Text = "购物车：0件商品";
                        }
                    }
                }
                else
                {
                    UIMessageBox.ShowInfo("购物车已经是空的");
                }
            };
            
            btnBuy.Click += (sender, e) => buy();
            
            return panel;
        }
        
        private Panel CreateOrdersPanel()
        {
            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(10);
            panel.BackColor = Color.White;
            
            // 标题和按钮面板
            // UIPanel topPanel = new UIPanel();
            // topPanel.Dock = DockStyle.Top;
            // topPanel.Height = 60;
            // topPanel.FillColor = Color.FromArgb(245, 245, 245);
            // topPanel.RectColor = Color.FromArgb(220, 220, 220);
            // topPanel.Padding = new Padding(20, 10, 20, 10);
                UIPanel topPanel = new UIPanel();
    topPanel.Location = new Point(10, 10);
    topPanel.Size = new Size(panel.ClientSize.Width - 20, 60);
    topPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    topPanel.FillColor = Color.FromArgb(245, 245, 245);
    topPanel.RectColor = Color.FromArgb(220, 220, 220);
    topPanel.Padding = new Padding(20, 10, 20, 10);
            
            UILabel lblTitle = new UILabel();
            lblTitle.Text = "历史订单";
            lblTitle.Font = new Font("微软雅黑", 14, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(80, 80, 80);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(200, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.BackColor = Color.FromArgb(0,0,0,0);
            
            btnRefreshOrders = new UIButton();
            btnRefreshOrders.Text = "刷新订单";
            btnRefreshOrders.Font = new Font("微软雅黑", 11);
            btnRefreshOrders.Location = new Point(740, 10);
            btnRefreshOrders.Size = new Size(120, 35);
            btnRefreshOrders.Style = UIStyle.Blue;
            btnRefreshOrders.FillColor = Color.FromArgb(80, 160, 255);
            btnRefreshOrders.RectColor = Color.FromArgb(60, 140, 235);
            btnRefreshOrders.ForeColor = Color.White;
            
            topPanel.Controls.Add(lblTitle);
            topPanel.Controls.Add(btnRefreshOrders);
            
            // 数据网格
            // dgvOrders = new UIDataGridView();
            // dgvOrders.Dock = DockStyle.Fill;
                dgvOrders = new UIDataGridView();
    dgvOrders.Location = new Point(10, 80);  // 顶部面板下方
    dgvOrders.Size = new Size(panel.ClientSize.Width - 20, panel.ClientSize.Height - 140);  // 计算高度
    dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrders.AllowUserToAddRows = false;
            dgvOrders.AllowUserToResizeColumns = false;
            dgvOrders.AllowUserToResizeRows = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersVisible = false;
            dgvOrders.BackgroundColor = Color.White;
            dgvOrders.BorderStyle = BorderStyle.None;
            dgvOrders.GridColor = Color.FromArgb(240, 240, 240);
            dgvOrders.Font = new Font("微软雅黑", 10);
            
            // 设置DataGridView样式
            dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            dgvOrders.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 11, FontStyle.Bold);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(80, 80, 80);
            dgvOrders.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvOrders.ColumnHeadersHeight = 40;
            dgvOrders.RowTemplate.Height = 40;
            
            panel.Controls.Add(topPanel);
            panel.Controls.Add(dgvOrders);
            
            // 事件处理
            btnRefreshOrders.Click += (sender, e) => LoadHistoryOrders();
            
            return panel;
        }

        private void AddViewDetailButtonColumn()
        {
            if (dgvOrders.Columns.Contains("操作")) return;
            
            // 添加查看详情按钮列
            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "操作";
            btnColumn.HeaderText = "操作";
            btnColumn.Text = "查看详情";
            btnColumn.UseColumnTextForButtonValue = true;
            btnColumn.Width = 100;
            btnColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            
            // 设置按钮样式
            btnColumn.DefaultCellStyle.BackColor = Color.FromArgb(80, 160, 255);
            btnColumn.DefaultCellStyle.ForeColor = Color.White;
            btnColumn.DefaultCellStyle.Font = new Font("微软雅黑", 9);
            
            dgvOrders.Columns.Add(btnColumn);
            
            // 添加按钮点击事件
            dgvOrders.CellClick += DgvOrders_CellClick;
        }

        private void DgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 确保点击的是"操作"列且不是标题行
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvOrders.Columns["操作"].Index)
            {
                // 获取订单号
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];
                
                if (row.Cells["订单号"].Value != null)
                {
                    int orderID = Convert.ToInt32(row.Cells["订单号"].Value);
                    
                    // 获取总金额
                    decimal totalAmount = 0;
                    if (row.Cells["总金额"].Value != null)
                    {
                        totalAmount = Convert.ToDecimal(row.Cells["总金额"].Value);
                    }
                    
                    // 显示订单详情窗口
                    ShowOrderDetail(orderID, totalAmount);
                }
            }
        }

        private void ShowOrderDetail(int orderID, decimal totalAmount)
        {
            try
            {
                OrderDetailForm detailForm = new OrderDetailForm(orderID, totalAmount);
                detailForm.ShowDialog();
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError($"打开订单详情失败：{ex.Message}");
            }
        }
        
        private void LoadDrinkTypes(UIComboBox cbo)
        {
            if (cbo == null) return;
            
            string sql = "SELECT DISTINCT DrinkType FROM Drinks ORDER BY DrinkType";
            DataTable dt = DatabaseService.ExecuteDataTable(sql);
            
            cbo.Items.Clear();
            cbo.Items.Add("全部");
            
            foreach (DataRow row in dt.Rows)
            {
                cbo.Items.Add(row["DrinkType"].ToString());
            }
            
            cbo.SelectedIndex = 0;
        }
        
        private void LoadCart()
        {
            if (dgvCart == null || lblTotal == null) return;
            
            // 创建数据表
            DataTable dt = new DataTable();
            
            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("饮品ID", typeof(int));  // 添加这一列
            dt.Columns.Add("饮品名称", typeof(string));
            dt.Columns.Add("数量", typeof(int));
            dt.Columns.Add("单价", typeof(decimal));
            dt.Columns.Add("小计", typeof(decimal));
            dt.Columns.Add("操作", typeof(string));
            
            int index = 1;
            decimal total = 0;
            
            foreach (var item in shoppingCart)
            {
                dt.Rows.Add(index++, item.DrinkID ,item.DrinkName, item.Quantity, 
                           item.Price, item.SubTotal, "删除");
                total += item.SubTotal;
            }
            
            dgvCart.DataSource = dt;
            
            // 设置列属性
            if (dgvCart.Columns.Count >= 6)
            {
                dgvCart.Columns["序号"].Width = 60;
                dgvCart.Columns["饮品名称"].Width = 380;
                dgvCart.Columns["数量"].Width = 60;
                dgvCart.Columns["单价"].Width = 100;
                dgvCart.Columns["小计"].Width = 120;
                dgvCart.Columns["操作"].Width = 80;
                
                dgvCart.Columns["单价"].DefaultCellStyle.Format = "0.00";
                dgvCart.Columns["小计"].DefaultCellStyle.Format = "0.00";
                dgvCart.Columns["单价"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCart.Columns["小计"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvCart.Columns["数量"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvCart.Columns["操作"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                
                dgvCart.Columns["操作"].DefaultCellStyle.ForeColor = Color.FromArgb(220, 60, 60);
                dgvCart.Columns["操作"].DefaultCellStyle.Font = new Font("微软雅黑", 9, FontStyle.Underline);
            }
            
            lblTotal.Text = $"总金额：{total:0.00}元";
            
            // 添加删除按钮点击事件
            dgvCart.CellClick -= DgvCart_CellClick;
            dgvCart.CellClick += DgvCart_CellClick;
        }

        private void DgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvCart.Columns["操作"].Index)
            {
                // 使用更安全的方式获取商品名称
                if (dgvCart.Rows[e.RowIndex].Cells["饮品名称"].Value != null)
                {
                    string drinkName = dgvCart.Rows[e.RowIndex].Cells["饮品名称"].Value.ToString();
                    
                    // 确认删除对话框
                    if (UIMessageBox.Show($"确定要删除 {drinkName} 吗？", 
                        "确认删除", UIStyle.Blue, UIMessageBoxButtons.OKCancel))
                    {
                        // 根据商品ID查找并删除
                        int drinkID = Convert.ToInt32(dgvCart.Rows[e.RowIndex].Cells["饮品ID"].Value);
                        var itemToRemove = shoppingCart.FirstOrDefault(item => item.DrinkID == drinkID);
                        if (itemToRemove != null)
                        {
                            shoppingCart.Remove(itemToRemove);
                            LoadCart();
                            if (lblCartInfo != null)
                            {
                                lblCartInfo.Text = $"购物车：{shoppingCart.Sum(item => item.Quantity)}件商品";
                            }
                            UIMessageBox.ShowSuccess("删除成功");
                        }
                    }
                }
            }
        }
        
        private void LoadHistoryOrders()
        {
            if (dgvOrders == null) return;
            
            string sql = @"SELECT o.OrderID as 订单号, 
                          TO_CHAR(o.OrderTime, 'YYYY-MM-DD HH24:MI:SS') as 下单时间,
                          o.TotalAmount as 总金额
                          FROM Orders o
                          WHERE o.PhoneNo = :phone
                          ORDER BY o.OrderTime DESC";
            
            OracleParameter param = new OracleParameter(":phone", LoginForm.CurrentUserPhone);
            
            try
            {
                historyOrdersData = DatabaseService.ExecuteDataTable(sql, param);
                dgvOrders.DataSource = historyOrdersData;
                
                if (historyOrdersData.Rows.Count > 0)
                {
                    dgvOrders.Columns["订单号"].Width = 60;
                    dgvOrders.Columns["下单时间"].Width = 380;
                    dgvOrders.Columns["总金额"].Width = 200;
                    
                    dgvOrders.Columns["总金额"].DefaultCellStyle.Format = "0.00";
                    dgvOrders.Columns["总金额"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    
                    // 设置行颜色
                    foreach (DataGridViewRow row in dgvOrders.Rows)
                    {
                        if (row.Index % 2 == 0)
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 255);
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);
                        }
                    }
                    AddViewDetailButtonColumn();
                }
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError("加载订单失败：" + ex.Message);
            }
        }
        
        private void addToShoppingCart(int drinkID, int quantity, string drinkName, string drinkType, decimal price, int stock)
        {
            // 检查购物车是否已有该商品
            var existingItem = shoppingCart.FirstOrDefault(item => item.DrinkID == drinkID);
            if (existingItem != null)
            {
                // 检查总数是否超过库存
                if (existingItem.Quantity + quantity > stock)
                {
                    throw new Exception($"添加数量超过库存！当前库存：{stock}，购物车已有：{existingItem.Quantity}");
                }
                existingItem.Quantity += quantity;
            }
            else
            {
                shoppingCart.Add(new CartItem
                {
                    DrinkID = drinkID,
                    DrinkName = drinkName,
                    DrinkType = drinkType,
                    Price = price,
                    Quantity = quantity,
                    Stock = stock
                });
            }
        }
        
        private void buy()
        {
            if (shoppingCart.Count == 0)
            {
                UIMessageBox.ShowWarning("购物车为空，请先添加商品！");
                return;
            }
            
            // 重新检查库存
            foreach (var item in shoppingCart)
            {
                string checkSql = "SELECT Stock FROM Drinks WHERE DrinkID = :drinkID";
                OracleParameter param = new OracleParameter(":drinkID", item.DrinkID);
                int stock = Convert.ToInt32(DatabaseService.ExecuteScalar(checkSql, param));
                
                if (stock < item.Quantity)
                {
                    UIMessageBox.ShowError($"商品 '{item.DrinkName}' 库存不足！当前库存：{stock}");
                    return;
                }
            }
            
            try
            {
                decimal totalAmount = shoppingCart.Sum(item => item.SubTotal);
                
                using (OracleConnection conn = new OracleConnection(DatabaseService.ConnectionString))
                {
                    conn.Open();
                    using (OracleTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            string orderSql = @"INSERT INTO Orders (PhoneNo, TotalAmount) 
                                              VALUES (:phone, :total) 
                                              RETURNING OrderID INTO :orderID";
                            
                            using (OracleCommand cmd = new OracleCommand(orderSql, conn))
                            {
                                cmd.Transaction = trans;
                                cmd.Parameters.Add(new OracleParameter(":phone", LoginForm.CurrentUserPhone));
                                cmd.Parameters.Add(new OracleParameter(":total", totalAmount));
                                
                                OracleParameter pOrderID = new OracleParameter(":orderID", OracleDbType.Int32)
                                {
                                    Direction = ParameterDirection.Output
                                };
                                cmd.Parameters.Add(pOrderID);
                                cmd.ExecuteNonQuery();
                                
                                int orderID = (int)(decimal)(Oracle.ManagedDataAccess.Types.OracleDecimal)pOrderID.Value;
                                
                                foreach (var item in shoppingCart)
                                {
                                    string detailSql = @"INSERT INTO Includes (OrderID, DrinkID, Quantity, HisPrice) 
                                                       VALUES (:orderID, :drinkID, :quantity, :price)";
                                    
                                    using (OracleCommand detailCmd = new OracleCommand(detailSql, conn))
                                    {
                                        detailCmd.Transaction = trans;
                                        detailCmd.Parameters.Add(new OracleParameter(":orderID", orderID));
                                        detailCmd.Parameters.Add(new OracleParameter(":drinkID", item.DrinkID));
                                        detailCmd.Parameters.Add(new OracleParameter(":quantity", item.Quantity));
                                        detailCmd.Parameters.Add(new OracleParameter(":price", item.Price));
                                        detailCmd.ExecuteNonQuery();
                                    }
                                    
                                    string updateSql = @"UPDATE Drinks 
                                                       SET Stock = Stock - :quantity 
                                                       WHERE DrinkID = :drinkID";
                                    
                                    using (OracleCommand updateCmd = new OracleCommand(updateSql, conn))
                                    {
                                        updateCmd.Transaction = trans;
                                        updateCmd.Parameters.Add(new OracleParameter(":quantity", item.Quantity));
                                        updateCmd.Parameters.Add(new OracleParameter(":drinkID", item.DrinkID));
                                        updateCmd.ExecuteNonQuery();
                                    }
                                }
                                trans.Commit();
                                
                                // 清空购物车并刷新界面
                                shoppingCart.Clear();
                                LoadCart();
                                InitializeDrinksGrid(); // 重新加载饮品库存和网格
                                ResetDrinkSelection();
                                
                                UIMessageBox.ShowSuccess($"下单成功！订单号：{orderID}，总金额：{totalAmount:0.00}元");
                            }
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw new Exception("下单失败：" + ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError(ex.Message);
            }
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
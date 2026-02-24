namespace DrinkShopSystem;
using Sunny.UI;

//截图需要：
// 1. 核心功能截图
// 2. 登陆时密码验证失败，手机号格式不正确
// 3. 注册时手机号已存在
// 4. 按类别查询商品
// 5. 库存不足时下单失败

// 仙草蜜的总数量设置为 21

/* 演示需要：
1. 登录界面 -> 注册界面 -> 输入已经注册的手机号 -> 注册合法账号 -> 登录刚刚的账号
2. 展示按照类别查询商品 -> 把 农夫山泉x5 加入购物车 -> 把 芬达x3 加入购物车 -> 把冰红茶x1 加入购物车 -> 把 农夫山泉x5 加入购物车 -> 跳转购物车界面展示
3. 在购物车页面展示农夫山泉的数量为 6 -> 删除刚加入的冰红茶 -> 点击清空购物车 -> 回到点单页面
4. 把 仙草蜜x20 加入购物车 -> 把 千岛湖x10 加入购物车（展示不能加到超过最大库存数量的设置）
5. 从Developer中将仙草蜜的库存设置为 5 模拟其他人抢先购买 -> 跳转购物车界面 -> 点击结算 -> 失败 -> 弹出提示信息，结算展示剩余数量不足（加入购物车后不一定能买到）
6. 删除仙草蜜 -> 跳转到点单页面重新点单 仙草蜜x5 -> 回到购物车 -> 点击结算 -> 成功 -> 跳转到订单页面展示订单信息 -> 跳转回主界面查看库存数量减少 
7. 查看历史订单 -> 退出系统，重新登录到另一个账号，发现订单内容不重复。
*/

/*
需要实现：
点单页面：不能加到超过最大数量。切换选中物品时，设置底部选择数量为0，添加两个按钮可以方便的加减物品数量。
总体使用物品的ID进行排序
    点单表项：整体呈现较方的矩形。显示商品ID，名称，当前库存数量，单价，类别。单击点单表项可以选择它，再次点击可以取消选择，点击其他表项会取消对它的选择。
        若库存为0，则换成较浅的颜色，商品名称颜色为黄色，库存显示售罄，而且不能被选中。
    一行可以显示4个商品，若剩余商品不足一行，则显示空白。
购物车页面：显示购物车项的列表，一行一个表项。最后有一个总计金额（删除时需要重新计算总计金额）
    购物车项：从左到右显示商品名称、数量、单价、小计、删除按钮
    底部有清空购物车的按钮，结算按钮。结算时需要重新观察库存是否够用
历史订单页面：显示历史订单的列表，一行一个表项。
    历史订单表项：显示订单号、下单时间、总金额、支付方式、订单状态。
    切换标签页至历史订单时就刷新一次，保留刷新订单按钮。
*/

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        // using (Icon appIcon = new Icon(typeof(Program).Assembly,
        //                         "DrinkShopSystem.logo.ico"))   // 命名空间.文件名
        // {
            string iconPath = Path.Combine(Application.StartupPath, "icon.ico");
                if (File.Exists(iconPath))
                {
                    // 创建主窗体实例前设置应用程序图标
                    Application.SetHighDpiMode(HighDpiMode.SystemAware);
                    
                    // 创建一个临时窗体来设置应用程序图标
                    using (var tempForm = new Form())
                    {
                        tempForm.Icon = new Icon(iconPath);
                        Application.Run(new LoginForm());
                    }
                }
            // 设置 SunnyUI 样式
            UIStyles.SetStyle(UIStyle.Blue);
            
            Application.Run(new LoginForm());
        // }
    }    
}
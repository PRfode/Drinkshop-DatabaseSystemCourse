using System;
using Sunny.UI;
namespace DrinkShopSystem
{
    public class User
    {
        public string PhoneNo { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserAddress { get; set; } = string.Empty;
        public string LoginPwd { get; set; } = string.Empty;
    }

    public class Drink
    {
        public int DrinkID { get; set; }
        public string DrinkName { get; set; } = string.Empty;
        public string DrinkType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public string PhoneNo { get; set; } = string.Empty;
        public DateTime OrderTime { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class OrderItem
    {
        public int OrderID { get; set; }
        public int DrinkID { get; set; }
        public int Quantity { get; set; }
        public decimal HisPrice { get; set; }
        public string DrinkName { get; set; } = string.Empty;
    }

    public class CartItem
    {
        public int DrinkID { get; set; }
        public string DrinkName { get; set; } = string.Empty;
        public string DrinkType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; }
        public decimal SubTotal { get { return Price * Quantity; } }
    }

    public static class UIHelper
    {
        public static void SetButtonStyle(UIButton button, UIStyle style)
        {
            switch (style)
            {
                case UIStyle.Blue:
                    button.FillColor = Color.FromArgb(80, 160, 255);
                    button.RectColor = Color.FromArgb(60, 140, 235);
                    button.ForeColor = Color.White;
                    break;
                case UIStyle.Green:
                    button.FillColor = Color.FromArgb(100, 200, 100);
                    button.RectColor = Color.FromArgb(80, 180, 80);
                    button.ForeColor = Color.White;
                    break;
                case UIStyle.Red:
                    button.FillColor = Color.FromArgb(220, 60, 60);
                    button.RectColor = Color.FromArgb(200, 40, 40);
                    button.ForeColor = Color.White;
                    break;
                case UIStyle.Gray:
                    button.FillColor = Color.FromArgb(220, 220, 220);
                    button.RectColor = Color.FromArgb(180, 180, 180);
                    button.ForeColor = Color.FromArgb(80, 80, 80);
                    break;
            }
        }
    }
}
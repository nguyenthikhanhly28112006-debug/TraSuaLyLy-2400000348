using System;

namespace TraSuaLyLyMVC.Models
{
    [Serializable]
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }

        public decimal SubTotal
        {
            get { return Price * Quantity; }
        }
    }
}

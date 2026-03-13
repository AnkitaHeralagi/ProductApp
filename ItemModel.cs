using System;
using System.Collections.Generic;
using System.Text;

namespace ProductApp
{
    internal class ItemModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double Price { get; set; }
        public double DiscountRate { get; set; }
        public ItemModel(int id, string name, double price, double discount)
        {
            ProductId = id;
            ProductName = name;
            Price = price;
            DiscountRate = discount;
        }
        public double GetFinalPrice()
        {
            double discountAmount = Price * DiscountRate / 100;
            return Price - discountAmount;
        }
        public void ShowDetails()
        {
            Console.WriteLine("\nProduct ID   : " + ProductId);
            Console.WriteLine("Product Name : " + ProductName);
            Console.WriteLine($"Actual Price : ${Price:F2}");
            Console.WriteLine("Discount %   : " + DiscountRate + "%");
            Console.WriteLine("Price After Discount : $" + GetFinalPrice().ToString("F2"));
        }
    }
}

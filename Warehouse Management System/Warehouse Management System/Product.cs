using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public class Product
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal BuyingPrice { get; set; }    
        public decimal SellingPrice { get; set; }   
        public Category Category { get; set; }

        public string Supplier { get; set; }   

        public Product(string name, int quantity, decimal buyingPrice, decimal sellingPrice, Category category, string supplier)
        {
            ID = IDGenerator.GetNewProductId();
            Name = name;
            Quantity = quantity;
            BuyingPrice = buyingPrice;
            SellingPrice = sellingPrice;
            Category = category;
            Supplier = supplier;
        }
    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public static class DataStorage
    {
        public static List<Product> Products = new List<Product>();

        public static List<Category> Categories = new List<Category>();

        public static List<CartItem> SoldItems = new List<CartItem>();

        public static List<Invoice> Invoices = new List<Invoice>();

        public static List<User> Users = new List<User>
        {
        new User("admin", "16582348", "admin"),
        new User("cash1", "12345", "cash1")
        };
        public static User CurrentUser { get; set; }

    }

}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public class Invoice
    {
        public int InvoiceNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime InvoiceDate { get; set; }
        public List<CartItem> Items { get; set; }
        public decimal TotalPrice => Items.Sum(i => i.TotalPrice);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public static class IDGenerator
    {
        private static int _productId = 1;

        public static int GetNewProductId()
        {
            return _productId++;
        }

        
    }
}

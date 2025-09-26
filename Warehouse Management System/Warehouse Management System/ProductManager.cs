using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public class ProductManager
    {
        private List<Product> products;

        public ProductManager(List<Product> existingProducts)
        {
            products = existingProducts;
        }

        public List<Product> GetAll()
        {
            return products;
        }

        //////////////////////////////////////////////////////////////////

        public void Add(Product product)
        {
            int newId = 1;
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].ID >= newId)
                {
                    newId = products[i].ID + 1;
                }
            }

            product.ID = newId;
            products.Add(product);
        }

        //////////////////////////////////////////////////////////////////

        public void Update(int id, Product updatedProduct)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].ID == id)
                {
                    products[i].Name = updatedProduct.Name;
                    products[i].Category = updatedProduct.Category;
                    products[i].BuyingPrice = updatedProduct.BuyingPrice;
                    products[i].SellingPrice = updatedProduct.SellingPrice;
                    products[i].Quantity = updatedProduct.Quantity;
                    break;
                }
            }
        }

        //////////////////////////////////////////////////////////////////

        public void Delete(int id)
        {
            Product toDelete = null;
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].ID == id)
                {
                    toDelete = products[i];
                    break;
                }
            }

            if (toDelete != null)
            {
                products.Remove(toDelete);
            }
        }

        //////////////////////////////////////////////////////////////////

    }

}

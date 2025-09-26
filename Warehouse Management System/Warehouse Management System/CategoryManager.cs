using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse_Management_System
{
    public class CategoryManager
    {
        private List<Category> categories;

        public CategoryManager(List<Category> existingCategories)
        {
            this.categories = existingCategories;
        }

        public List<Category> GetAll()
        {
            return categories;
        }
        //////////////////////////////////////////////////////////////////

        public void Add(Category category)
        {
            int newId = 1;
            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i].CategoryId >= newId)
                {
                    newId = categories[i].CategoryId + 1;
                }
            }

            category.CategoryId = newId;
            categories.Add(category);
        }
        //////////////////////////////////////////////////////////////////

        public void Update(int id, Category updatedCategory)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i].CategoryId == id)
                {
                    categories[i].Name = updatedCategory.Name;
                    break;
                }
            }
        }
        //////////////////////////////////////////////////////////////////

        public void Delete(int id)
        {
            Category toDelete = null;
            for (int i = 0; i < categories.Count; i++)
            {
                if (categories[i].CategoryId == id)
                {
                    toDelete = categories[i];
                    break;
                }
            }

            if (toDelete != null)
            {
                categories.Remove(toDelete);
            }
        }
        //////////////////////////////////////////////////////////////////

    }
}

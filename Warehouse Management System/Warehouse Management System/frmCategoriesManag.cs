using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Warehouse_Management_System
{
    public partial class frmCategoriesManag : Form
    {
        private List<Category> categories;
        private CategoryManager categoryManager;


        public frmCategoriesManag(List<Category> categories)
        {
            InitializeComponent();
            this.categories = categories; 
            this.categoryManager = new CategoryManager(this.categories);
            RefreshList();
        }

        #region Methods

        private void RefreshList()
        {

            ls_Categories.DataSource = null;
            ls_Categories.DataSource = categories;
            ls_Categories.DisplayMember = "Name";
        }



        #endregion


        #region Load Form
        private void frmCategoriesManag_Load(object sender, EventArgs e)
        {
            txt_CategoryName.Clear();

            #region Tool Tip

            toolTip1.SetToolTip(btn_Add, "إضافة فئة جديد (Enter)");
            toolTip1.SetToolTip(btn_Edit, "تعديل الفئة المحدد (Ctrl + E)");
            toolTip1.SetToolTip(btn_Delete, "حذف الفئة المحدد (Del)");

            #endregion
        }

        #endregion


        #region Operation
        private void btn_Add_Click(object sender, EventArgs e)
        {
            string newName = txt_CategoryName.Text;

            if (newName != "")
            {
                bool found = false;

                List<Category> allCategories = categoryManager.GetAll();

                for (int i = 0; i < allCategories.Count; i++)
                {
                    if (allCategories[i].Name.ToLower() == newName.ToLower())
                    {
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    MessageBox.Show("The category already exists!");
                }
                else
                {
                    Category newCategory = new Category(newName);
                    categoryManager.Add(newCategory);
                    RefreshList();
                    txt_CategoryName.Clear();
                }
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (ls_Categories.SelectedIndex >= 0)
            {
                string newName = txt_CategoryName.Text.Trim();

                if (newName == "")
                {
                    MessageBox.Show("Type the category name ");
                    return;
                }

                Category selectedCategory = (Category)ls_Categories.SelectedItem;

                List<Category> allCategories = categoryManager.GetAll();

                for (int i = 0; i < allCategories.Count; i++)
                {
                    if (allCategories[i].CategoryId != selectedCategory.CategoryId &&
                        allCategories[i].Name.ToLower() == newName.ToLower())
                    {
                        MessageBox.Show("There is another category with the same name!");
                        return;
                    }
                }

                Category updated = new Category(newName);
                categoryManager.Update(selectedCategory.CategoryId, updated);
                RefreshList();
                txt_CategoryName.Clear();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ls_Categories.SelectedIndex < 0)
            {
                MessageBox.Show("الرجاء اختيار صنف للحذف.");
                return;
            }

            Category selectedCategory = (Category)ls_Categories.SelectedItem;

            // رسالة تأكيد
            DialogResult result = MessageBox.Show(
                "هل أنت متأكد أنك تريد حذف هذا الصنف؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                // التحقق إن كان الصنف يحتوي على منتجات مرتبطة به
                List<Product> relatedProducts = new List<Product>();
                foreach (Product p in DataStorage.Products)
                {
                    if (p.Category != null && p.Category.CategoryId == selectedCategory.CategoryId)
                    {
                        relatedProducts.Add(p);
                    }
                }

                if (relatedProducts.Count > 0)
                {
                    DialogResult confirm = MessageBox.Show(
                        "هذا الصنف يحتوي على منتجات مرتبطة به، سيتم حذفها مع الصنف. هل تريد المتابعة؟",
                        "تأكيد الحذف",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm == DialogResult.No)
                        return;

                    // حذف كل المنتجات المرتبطة
                    for (int i = DataStorage.Products.Count - 1; i >= 0; i--)
                    {
                        Product p = DataStorage.Products[i];
                        if (p.Category != null && p.Category.CategoryId == selectedCategory.CategoryId)
                        {
                            DataStorage.Products.RemoveAt(i);
                        }
                    }
                }

                // حذف الصنف
                categoryManager.Delete(selectedCategory.CategoryId);
                RefreshList();
                MessageBox.Show("تم حذف الصنف والمنتجات المرتبطة به بنجاح.");
            }
        }
        #endregion


        #region load listbox
        private void ls_Categories_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ls_Categories.SelectedIndex >= 0)
            {
                txt_CategoryName.Text = categories[ls_Categories.SelectedIndex].Name;
            }
        }

        #endregion


        #region Navegation Bar

        private void btn_ExitNav_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        #endregion


        #region Key Control
        private void frmCategoriesManag_KeyDown(object sender, KeyEventArgs e)
        {
            //Add Category
            if (e.KeyCode == Keys.Enter)
            {
                btn_Add.PerformClick();
                e.Handled = true;
            }

            //Edit Category
            else if (e.Control && e.KeyCode == Keys.E)
            {
                btn_Edit.PerformClick();
                e.Handled = true;
            }

            //Delete Category
            else if (e.KeyCode == Keys.Delete)
            {
                btn_Delete.PerformClick();
                e.Handled = true;
            }
        }

        #endregion

    }
}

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
    public partial class frmProductManagement : Form
    {
        private Product selectedProduct = null;

        private ProductManager productManager;


        public frmProductManagement()
        {
            InitializeComponent();
            productManager = new ProductManager(DataStorage.Products);
            RefreshProductGrid();
            LoadCategories();
        }


        #region Methods

        private void RefreshProductGrid()
        {
            grt_Product.DataSource = null;

            if (productManager.GetAll() != null)
                grt_Product.DataSource = productManager.GetAll().ToList();
            else
                grt_Product.DataSource = new List<Product>();
        }

        private void ClearForm()
        {
            txt_ProductName.Clear();
            txt_BuyingPrice.Clear();
            txt_SellingPrice.Clear();
            txt_Supplier.Clear();
            num_Quantity.Value = 1;
            cmb_Category.SelectedIndex = -1;
        }

        private void LoadCategories()
        {

            cmb_Category.DataSource = null;
            cmb_Category.DataSource = DataStorage.Categories;
        }


        #endregion


        #region Navigation Bar  

        private void btn_ExitNavBar_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btn_MinNavBar_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_Menu_Click(object sender, EventArgs e)
        {
            if (panelSideBar.Width == 60)
                panelSideBar.Width = 165;
            else
                panelSideBar.Width = 60;
        }


        #endregion


        #region Switch between interfaces


        private void btn_ManageCategories_Click(object sender, EventArgs e)
        {
            frmCategoriesManag frm_Category = new frmCategoriesManag(DataStorage.Categories);
            frm_Category.ShowDialog();

            cmb_Category.DataSource = null;
            cmb_Category.DataSource = DataStorage.Categories;
        }

        private void btn_POS_Click(object sender, EventArgs e)
        {
            POSForm posForm = new POSForm();
            posForm.Show();
            this.Hide();
        }

        private void btn_Report_Click(object sender, EventArgs e)
        {
            frmReport frm_Report = new frmReport();
            frm_Report.ShowDialog();
        }

        private void btn_About_Click(object sender, EventArgs e)
        {
            frmAbout frm_About = new frmAbout(); 
            frm_About.ShowDialog();
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            this.Close();
        }

        #endregion


        #region Operation Management

        private void btn_AddProduct_Click(object sender, EventArgs e)
        {
            // التحقق من اختيار فئة
            if (cmb_Category.SelectedItem == null)
            {
                MessageBox.Show("Please select a Category");
                return;
            }

            // التحقق من اسم المنتج
            if (string.IsNullOrWhiteSpace(txt_ProductName.Text))
            {
                MessageBox.Show("Please enter the Product Name");
                return;
            }

            // التحقق من سعر الشراء
            if (!decimal.TryParse(txt_BuyingPrice.Text, out decimal buyingPrice) || buyingPrice <= 0)
            {
                MessageBox.Show("Invalid Purchase Price");
                return;
            }

            // التحقق من سعر البيع
            if (!decimal.TryParse(txt_SellingPrice.Text, out decimal sellingPrice) || sellingPrice <= 0)
            {
                MessageBox.Show("Invalid Sale Price");
                return;
            }

            // التحقق من الكمية
            if (num_Quantity.Value <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return;
            }

            // التحقق من اسم المورد
            string supplier;
            if (txt_Supplier.Text == null || txt_Supplier.Text.Trim() == "")
            {
                supplier = "Unknown";
            }
            else
            {
                supplier = txt_Supplier.Text;
            }

            // إنشاء المنتج
            Product newProduct = new Product(
                txt_ProductName.Text.Trim(),
                (int)num_Quantity.Value,
                buyingPrice,
                sellingPrice,
                (Category)cmb_Category.SelectedItem,
                supplier
            );

            // إضافة المنتج
            productManager.Add(newProduct);

            // تحديث الجدول وتفريغ الحقول
            RefreshProductGrid();
            ClearForm();
        }

        private void btn_EditProduct_Click(object sender, EventArgs e)
        {


            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a product to modify..");
                return;
            }

            if (!decimal.TryParse(txt_BuyingPrice.Text, out decimal buyingPrice) ||
                !decimal.TryParse(txt_SellingPrice.Text, out decimal sellingPrice))
            {
                MessageBox.Show("Prices are invalid..");
                return; 
            }

            Product updatedProduct = new Product(
                txt_ProductName.Text,
                (int)num_Quantity.Value,
                buyingPrice,
                sellingPrice,
                (Category)cmb_Category.SelectedItem,
                txt_Supplier.Text
            );

            updatedProduct.ID = selectedProduct.ID;

            productManager.Update(selectedProduct.ID, updatedProduct);
            RefreshProductGrid();
            ClearForm();
            selectedProduct = null;
            cmb_Category.Enabled = true;


        }

        private void btn_DeleteProduct_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Please select a Product to Delete..");
                return;
            }


            productManager.Delete(selectedProduct.ID);

            RefreshProductGrid();
            ClearForm();
            selectedProduct = null;
            cmb_Category.Enabled = true;
        }


        #endregion


        #region Form Load
        private void frmProductManagement_Load(object sender, EventArgs e)
        {
            RefreshProductGrid();
            ClearForm();

            this.KeyDown += frmProductManagement_KeyDown;

            btn_frmProdducts.Checked = true;

            #region Tool Tip

            toolTip.SetToolTip(btn_AddProduct, "إضافة منتج جديد (Enter)");
            toolTip.SetToolTip(btn_EditProduct, "تعديل المنتج المحدد (Ctrl + E)");
            toolTip.SetToolTip(btn_DeleteProduct, "حذف المنتج المحدد (Del)");
            toolTip.SetToolTip(btn_ManageCategories, "إدارة الفئات (Ctrl + Shift + C)");
            toolTip.SetToolTip(btn_POS, "نقطة البيع (Ctrl + Shift + P)");
            toolTip.SetToolTip(btn_Report, "التقارير (Ctrl + Shift + R)");
            toolTip.SetToolTip(btn_About, "حول (Ctrl + Shift + I)");
            toolTip.SetToolTip(btn_ExitNavBar, "اغلاق");
            toolTip.SetToolTip(btn_MinNavBar, "تصغير النافذة");

            #endregion

        }

        #endregion


        #region Data Grid View
        private void grt_Product_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedProduct = (Product)grt_Product.Rows[e.RowIndex].DataBoundItem;

                txt_ProductName.Text = selectedProduct.Name;
                txt_BuyingPrice.Text = selectedProduct.BuyingPrice.ToString();
                txt_SellingPrice.Text = selectedProduct.SellingPrice.ToString();
                txt_Supplier.Text = selectedProduct.Supplier;
                num_Quantity.Value = selectedProduct.Quantity;
                if (cmb_Category.Items.Contains(selectedProduct.Category))
                    cmb_Category.SelectedItem = selectedProduct.Category;
                else
                    cmb_Category.SelectedIndex = -1;
            }
            cmb_Category.Enabled = false;
        }


        #endregion


        #region Key Control
        private void frmProductManagement_KeyDown(object sender, KeyEventArgs e)
        {
            //ADD Product
            if (e.KeyCode == Keys.Enter)
            {
                btn_AddProduct.PerformClick();
                e.Handled = true;
            }

            //Edit Product 
            else if (e.Control && e.KeyCode == Keys.E)
            {
                btn_EditProduct.PerformClick();
                e.Handled = true;
            }

            //Delete Product 
            else if (e.KeyCode == Keys.Delete)
            {
                btn_DeleteProduct.PerformClick();
                e.Handled = true;
            }

            //Open Categories Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.C)
            {
                btn_ManageCategories.PerformClick();
                e.Handled = true;
            }

            //Open POS Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.P)
            {
                btn_POS.PerformClick();
                e.Handled = true;
            }

            // Open Report Form
            else if (e.Control && e.Shift && e.KeyCode == Keys.R)
            {
                btn_Report.PerformClick();
                e.Handled = true;
            }

            //Open About Form
            else if (e.Control && e.Shift && e.KeyCode == Keys.I)
            {
                btn_About.PerformClick();
                e.Handled = true;
            }

        }

        #endregion

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshProductGrid();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;


namespace Warehouse_Management_System
{
    public partial class POSForm : Form
    {

        public static List<CartItem> cart = new List<CartItem>();


        public POSForm()
        {
            InitializeComponent();
            LoadProductsToComboBox();
            RefreshCartGrid();
        }


        #region Methods 

        private string customerName = "";

        private void LoadProductsToComboBox()
        {
            cmbProducts.DataSource = null;
            cmbProducts.DataSource = DataStorage.Products;
            cmbProducts.DisplayMember = "Name";
        }

        private void RefreshCartGrid()
        {
            grtCart.DataSource = null;

            var cartDisplayList = cart.Select(item => new
            {
                Product = item.Product.Name,
                Price = item.Product.SellingPrice,
                Quantity = item.Quantity,
                TotalPrice = item.TotalPrice
            }).ToList();

            grtCart.DataSource = cartDisplayList;
        }

        private void ClearForm()
        {
            cmbProducts.SelectedIndex = -1;
            numQuantity.Value = 1;
        }

        #endregion


        #region Operation Management

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (cmbProducts.SelectedItem == null)
            {
                MessageBox.Show("Please select a product");
                return;
            }

            Product selectedProduct = (Product)cmbProducts.SelectedItem;
            int quantity = (int)numQuantity.Value;

            if (quantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0");
                return;
            }

            if (selectedProduct.Quantity < quantity)
            {
                MessageBox.Show("Insufficient quantity in stock");
                return;
            }

            // إنقاص الكمية من المخزون
            selectedProduct.Quantity -= quantity;

            // تحقق إذا المنتج موجود مسبقاً بالسلة
            CartItem existingItem = cart.FirstOrDefault(item => item.Product == selectedProduct);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.TotalPrice = existingItem.Quantity * selectedProduct.SellingPrice;
            }
            else
            {
                CartItem item = new CartItem
                {
                    Product = selectedProduct,

                    Quantity = quantity,
                    TotalPrice = selectedProduct.SellingPrice * quantity
                };
                cart.Add(item);
            }
            RefreshCartGrid();
            LoadProductsToComboBox();
            numQuantity.Value = 1;
            cmbProducts.SelectedIndex = -1;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (grtCart.SelectedRows.Count > 0)
            {
                string oldProductName = grtCart.SelectedRows[0].Cells["Product"].Value.ToString();

                CartItem item = cart.FirstOrDefault(ci => ci.Product.Name == oldProductName);
                if (item == null)
                {
                    MessageBox.Show("The specified item was not found in the Cart..");
                    return;
                }

                // المنتج الجديد المختار من القائمة
                Product newProduct = cmbProducts.SelectedItem as Product;
                if (newProduct == null)
                {
                    MessageBox.Show("Please select a new product from the list..");
                    return;
                }

                int newQty = (int)numQuantity.Value;
                if (newQty <= 0)
                {
                    MessageBox.Show("Quantity must be greater than 0 ");
                    return;
                }

                // إعادة الكمية القديمة للمخزون
                item.Product.Quantity += item.Quantity;

                // تحقق من توفر الكمية للمنتج الجديد
                if (newProduct.Quantity < newQty)
                {
                    MessageBox.Show("Insufficient Quantity in stock for the new product..");
                    // استرجاع التغيير إذا ما تمت العملية
                    item.Product.Quantity -= item.Quantity;
                    return;
                }

                // خصم الكمية من المنتج الجديد
                newProduct.Quantity -= newQty;

                // تعديل العنصر في السلة
                item.Product = newProduct;
                item.Quantity = newQty;
                item.TotalPrice = newProduct.SellingPrice * newQty;

                RefreshCartGrid();
                LoadProductsToComboBox();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Please select an item to Edit..");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (grtCart.SelectedRows.Count > 0)
            {
                string selectedProductName = grtCart.SelectedRows[0].Cells["Product"].Value.ToString();

                CartItem item = null;
                foreach (var cartItem in cart)
                {
                    if (cartItem.Product.Name == selectedProductName)
                    {
                        item = cartItem;
                        break;
                    }
                }

                if (item != null)
                {
                    item.Product.Quantity += item.Quantity;

                    cart.Remove(item);

                    RefreshCartGrid();
                    LoadProductsToComboBox();
                }
                else
                {
                    MessageBox.Show("The product was not found in the cart..");
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete..");
            }
        }


        //////////////////////////////////////////////////////////////////////

        #endregion


        #region Switch between interfaces
        private void btnProdducts_Click(object sender, EventArgs e)
        {
            if (DataStorage.CurrentUser.Role.ToLower() != "admin")
            {
                MessageBox.Show("Access Denied: Only admins can access this section.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmProductManagement frm_Product = new frmProductManagement();
            frm_Product.Show();
            this.Hide();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            if (DataStorage.CurrentUser.Role.ToLower() != "admin")
            {
                MessageBox.Show("Access Denied: Only admins can access this section.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmCategoriesManag frm_Category = new frmCategoriesManag(DataStorage.Categories);
            frm_Category.ShowDialog();
        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            customerName = txtCustomerName.Text.Trim();

            if (string.IsNullOrEmpty(customerName))
            {
                MessageBox.Show("Please enter the customer name before printing the invoice..");
                return;
            }

            InvoiceForm invoiceForm = new InvoiceForm(cart, customerName);
            invoiceForm.ShowDialog();
            RefreshCartGrid();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            if (DataStorage.CurrentUser.Role.ToLower() != "admin")
            {
                MessageBox.Show("Access Denied: Only admins can access this section.", "Permission Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            frmReport frm_Report = new frmReport();
            frm_Report.ShowDialog();
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            this.Close();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            frmAbout frm_About = new frmAbout();
            frm_About.ShowDialog();
        }

        //////////////////////////////////////////////////////////////////////

        #endregion


        #region Navegation Bar
        private void btn_exit_nav_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void Btn_Minimize_Nav_Click_1(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }


        //////////////////////////////////////////////////////////////////////

        #endregion


        #region Form Load 
        private void POSForm_Load(object sender, EventArgs e)
        {
            cmbProducts.DataSource = null;
            cmbProducts.DataSource = DataStorage.Products;
            numQuantity.Value = 1;

            LoadProductsToComboBox();
            RefreshCartGrid();
            ClearForm();

            btnPOS.Checked = true;
            this.KeyDown += POSForm_KeyDown;

            #region Tool Tip

            toolTip.SetToolTip(btnAdd, "إضافة منتج (Enter)");
            toolTip.SetToolTip(btnEdit, "تعديل المنتج المحدد (Ctrl + E)");
            toolTip.SetToolTip(btnDelete, "حذف المنتج المحدد (Del)");
            toolTip.SetToolTip(btnCategories, "إدارة الفئات (Ctrl + Shift + C)");
            toolTip.SetToolTip(btnMain, "الواجهة الرئيسية (Ctrl + Shift + M)");
            toolTip.SetToolTip(btnReport, "التقارير (Ctrl + Shift + R)");
            toolTip.SetToolTip(btnPrintInvoice, "طباعة الفاتورة (F10)");
            toolTip.SetToolTip(btnProdducts, "إدارة المنتجات (Ctrl + Shift + P)");
            toolTip.SetToolTip(btnAbout, "حول (Ctrl + Shift + I)");
            toolTip.SetToolTip(btn_exit_nav, "اغلاق");
            toolTip.SetToolTip(btn_MinNav, "تصغير النافذة");



            #endregion

        }

        #endregion


        #region Data Grid View 
        private void grtCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.RowIndex < grtCart.Rows.Count && !grtCart.Rows[e.RowIndex].IsNewRow)
            {
                string productName = grtCart.Rows[e.RowIndex].Cells["Product"].Value.ToString();

                Product selectedProduct = DataStorage.Products.FirstOrDefault(p => p.Name == productName);
                if (selectedProduct != null)
                {
                    cmbProducts.SelectedItem = selectedProduct;
                    numQuantity.Value = 1;
                }

            }

        }

        #endregion


        #region Side Bar
        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (panel_SlideBar.Width == 60)
                panel_SlideBar.Width = 165;
            else
                panel_SlideBar.Width = 60;
        }

        #endregion


        #region Key Control
        private void POSForm_KeyDown(object sender, KeyEventArgs e)
        {
            //ADD Product 
            if (e.KeyCode == Keys.Enter)
            {
                btnAdd.PerformClick();
                e.Handled = true;
            }

            //Edit Product
            else if (e.Control && e.KeyCode == Keys.E)
            {
                btnEdit.PerformClick();
                e.Handled = true;
            }

            //Delete Product 
            else if (e.KeyCode == Keys.Delete)
            {
                btnDelete.PerformClick();
                e.Handled = true;
            }

            //Open Categories Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.C)
            {
                btnCategories.PerformClick();
                e.Handled = true;
            }

            //Open Product Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.P)
            {
                btnProdducts.PerformClick();
                e.Handled = true;
            }

            //Open Report Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.R)
            {
                btnReport.PerformClick();
                e.Handled = true;
            }

            //Open About Form
            else if (e.Control && e.Shift && e.KeyCode == Keys.I)
            {
                btnAbout.PerformClick();
                e.Handled = true;
            }

            //Print Invoice 
            else if (e.KeyCode == Keys.F10)
            {
                btnPrintInvoice.PerformClick();
                e.Handled = true;
            }

        }

        #endregion


    }
}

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
    public partial class frmReport : Form
    {
        public frmReport()
        {
            InitializeComponent();
            LoadInvoicesData();
            DataGridView();
            LoadStockData();
        }

        #region Method
        private void DataGridView()
        {
            grt_Sales.Visible = false;
            grt_CurrentStock.Visible = false;
            grd_CategoryProducts.Visible = false;
            txt_CategorySearch.Visible = false;
            btn_SearchCategory.Visible = false;
        }

        #endregion


        #region Navegation Bar
        private void btnExitNav_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (panel_SlideBar.Width == 60)
                panel_SlideBar.Width = 165;
            else
                panel_SlideBar.Width = 60;
        }

        #endregion


        #region Switch between Reports
        private void btnStockReport_Click(object sender, EventArgs e)
        {
            DataGridView();
            grt_CurrentStock.Visible = true;
        }

        private void btnSalesReport_Click(object sender, EventArgs e)
        {
            DataGridView();
            grt_Sales.Visible = true;
        }

        private void btnCategoiesReport_Click(object sender, EventArgs e)
        {
            DataGridView();
            grd_CategoryProducts.Visible = true;
            txt_CategorySearch.Visible = true;
            btn_SearchCategory.Visible = true;
        }


        #endregion


        #region OK Button
        private void btn_OK_Click(object sender, EventArgs e)
        {
            DataGridView();
        }

        #endregion


        #region switch between Interface
        private void btnPOS_Click(object sender, EventArgs e)
        {
            POSForm frm_pos = new POSForm();
            frm_pos.Show();
            this.Close();
        }

        private void btnProdducts_Click(object sender, EventArgs e)
        {
            frmProductManagement frm_porduct = new frmProductManagement();
            frm_porduct.Show();
            this.Close();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            frmCategoriesManag frm_category = new frmCategoriesManag(DataStorage.Categories);
            frm_category.ShowDialog();

        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            this.Close();
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            frmAbout frm_about = new frmAbout();
            frm_about.ShowDialog();
        }

        #endregion


        //=================== Sales Report ============================

        #region Load Invoice Data
        private void LoadInvoicesData()
        {
            grt_Sales.Rows.Clear();
            grt_Sales.Columns.Clear();

            grt_Sales.Columns.Add("InvoiceNumber", "Invoice #");
            grt_Sales.Columns.Add("CustomerName", "Customer");
            grt_Sales.Columns.Add("Date", "Date");
            grt_Sales.Columns.Add("Total", "Total Price");

            foreach (var invoice in DataStorage.Invoices)
            {
                grt_Sales.Rows.Add(
                    invoice.InvoiceNumber,
                    invoice.CustomerName,
                    invoice.InvoiceDate.ToString("yyyy/MM/dd"),
                    invoice.TotalPrice.ToString("N0")
                );
            }

            grt_Sales.CellDoubleClick += grt_Sales_CellDoubleClick;
        }

        #endregion

        #region Show Invoice Details

        private void grt_Sales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {


            if (e.RowIndex >= 0)
            {
                int invoiceNumber = Convert.ToInt32(grt_Sales.Rows[e.RowIndex].Cells["InvoiceNumber"].Value);

                Invoice selectedInvoice = DataStorage.Invoices
                    .FirstOrDefault(inv => inv.InvoiceNumber == invoiceNumber);

                if (selectedInvoice != null)
                {
                    ShowInvoiceDetails(selectedInvoice);
                }
            }
        }

        private void ShowInvoiceDetails(Invoice invoice)
        {
            Form detailsForm = new Form();
            detailsForm.Text = "Invoice #" + invoice.InvoiceNumber + " - " + invoice.CustomerName;
            detailsForm.Width = 700;
            detailsForm.Height = 500;
            detailsForm.StartPosition = FormStartPosition.CenterScreen;

            DataGridView detailsGrid = new DataGridView();
            detailsGrid.Dock = DockStyle.Fill;
            detailsGrid.ReadOnly = true;
            detailsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // إضافة الأعمدة
            detailsGrid.Columns.Add("Product", "Product");
            detailsGrid.Columns.Add("Quantity", "Quantity");
            detailsGrid.Columns.Add("Price", "Unit Price");
            detailsGrid.Columns.Add("Total", "Total");

            // تعبئة الصفوف من العناصر في الفاتورة
            for (int i = 0; i < invoice.Items.Count; i++)
            {
                var item = invoice.Items[i];
                detailsGrid.Rows.Add(
                    item.Product.Name,
                    item.Quantity,
                    item.Product.SellingPrice.ToString("N0"),
                    item.TotalPrice.ToString("N0")
                );
            }

            // إضافة شبكة البيانات للنموذج
            detailsForm.Controls.Add(detailsGrid);

            // عرض النموذج
            detailsForm.ShowDialog();
        }

        #endregion

        //==================== Stock Report ===========================

        #region Load Stock Data
        private void LoadStockData()
        {
            grt_CurrentStock.Rows.Clear();
            grt_CurrentStock.Columns.Clear();


            grt_CurrentStock.Columns.Add("ProductName", "Product");
            grt_CurrentStock.Columns.Add("Quantity", "Quantity");
            grt_CurrentStock.Columns.Add("Category", "Category");
            grt_CurrentStock.Columns.Add("Supplier", "Supplier");

            foreach (var product in DataStorage.Products)
            {
                grt_CurrentStock.Rows.Add(product.Name, product.Quantity, product.Category, product.Supplier);
            }
        }


        #endregion

        //==================== Category Report ===========================

        #region Search
        private void btn_SearchCategory_Click(object sender, EventArgs e)
        {
            string categoryName = txt_CategorySearch.Text.Trim();

            if (categoryName == null || categoryName == "")
            {
                MessageBox.Show("Please enter a category name ");
                return;
            }

            Category foundCategory = null;

            // البحث عن الفئة حسب الاسم (بدون LINQ)
            if (DataStorage.Categories != null)
            {
                for (int i = 0; i < DataStorage.Categories.Count; i++)
                {
                    if (string.Compare(DataStorage.Categories[i].Name, categoryName, true) == 0) // ignore case
                    {
                        foundCategory = DataStorage.Categories[i];
                        break;
                    }
                }
            }

            if (foundCategory == null)
            {
                MessageBox.Show("Category not found !");
                grd_CategoryProducts.DataSource = null;
                return;
            }

            // استخراج المنتجات التابعة لها (بدون LINQ)
            List<Product> products = new List<Product>();
            if (DataStorage.Products != null)
            {
                for (int i = 0; i < DataStorage.Products.Count; i++)
                {
                    if (DataStorage.Products[i].Category == foundCategory)
                    {
                        products.Add(DataStorage.Products[i]);
                    }
                }
            }

            grd_CategoryProducts.DataSource = null;
            grd_CategoryProducts.DataSource = products;
        }
        #endregion

        #region form 
        private void frmReport_Load(object sender, EventArgs e)
        {
            btnReport.Checked = true;

            AutoCompleteStringCollection categorySuggestions = new AutoCompleteStringCollection();

            if (DataStorage.Categories != null)
            {
                for (int i = 0; i < DataStorage.Categories.Count; i++)
                {
                    categorySuggestions.Add(DataStorage.Categories[i].Name);
                }
            }

            txt_CategorySearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txt_CategorySearch.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txt_CategorySearch.AutoCompleteCustomSource = categorySuggestions;
        }

        private void frmReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_SearchCategory.PerformClick();
                e.Handled = true;
            }
        }

        #endregion
    }
}


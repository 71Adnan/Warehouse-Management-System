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
    public partial class frmMain : Form
    {

        public frmMain()
        {
            InitializeComponent();
            LoadCategories();
            LoadProduct();
        }

        #region Method

        public void permissions()
        {
            btn_ProductManag.Visible = false;
            btn_ManageCategories.Visible = false;
            btn_POS.Visible = false;
            btn_Report.Visible = false;
            txtPassword.Text = "";
            txtUsername.Text = "";
        }

        private void LoadCategories()
        {

            if (DataStorage.Categories == null || DataStorage.Categories.Count == 0)
            {
                DataStorage.Categories = new List<Category>();
                DataStorage.Categories.Add(new Category(1,"Electronics"));
                DataStorage.Categories.Add(new Category(2,"Clothes"));
                DataStorage.Categories.Add(new Category(3,"food"));
            }
        }

        private void LoadProduct()
        {
            if (DataStorage.Products == null || DataStorage.Products.Count == 0)
            {
                DataStorage.Products = new List<Product>();

                // تأكد إنه التصنيفات موجودة قبل الاستعمال
                Category electronics = null;
                Category clothes = null;
                Category food = null;

                // البحث اليدوي عن الأصناف
                int i = 0;
                while (DataStorage.Categories != null && i < DataStorage.Categories.Count)
                {
                    if (DataStorage.Categories[i].Name == "Electronics")
                        electronics = DataStorage.Categories[i];
                    else if (DataStorage.Categories[i].Name == "Clothes")
                        clothes = DataStorage.Categories[i];
                    else if (DataStorage.Categories[i].Name == "food")
                        food = DataStorage.Categories[i];
                    i++;
                }

                // إضافة المنتجات دفعة وحدة
                DataStorage.Products.Add(new Product("PC", 5, 500, 650, electronics, "ASUS"));
                DataStorage.Products.Add(new Product("Salad", 7, 10, 15, food, "KFC"));
                DataStorage.Products.Add(new Product("chicken", 12, 40, 55, food, "KFC"));
                DataStorage.Products.Add(new Product("T-Shirt", 21, 21, 32, clothes, "Nike"));
                DataStorage.Products.Add(new Product("pants", 18, 30, 45, clothes, "Adidas"));
            }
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


        #endregion


        #region Switch between interfaces

        private void btn_ProductManag_Click(object sender, EventArgs e)
        {
            frmProductManagement frm_Product = new frmProductManagement();
            frm_Product.Show();
            this.Hide();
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

        private void btn_ManageCategories_Click(object sender, EventArgs e)
        {
            frmCategoriesManag frmCategories =new frmCategoriesManag(DataStorage.Categories);
            frmCategories.ShowDialog();
        }


        #endregion


        #region Key Control
        private void frmMain_KeyDown(object sender, KeyEventArgs e)
        {
            //Login
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
                e.Handled = true;
            }

            //Open Product Form 
            if (e.Control && e.Shift && e.KeyCode == Keys.P)
            {
                btn_ProductManag.PerformClick();
                e.Handled = true;
            }

            //Open POS Form 
            else if (e.Control && e.Shift && e.KeyCode == Keys.O)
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


        #region Load Form
        private void frmMain_Load(object sender, EventArgs e)
        {
            permissions();

            #region Tool Tip

            toolTip.SetToolTip(btn_ProductManag, "إدارة المنتجات (Ctrl + Shift + P)");
            toolTip.SetToolTip(btn_POS, "نقطة البيع (Ctrl + Shift + O)");
            toolTip.SetToolTip(btn_Report, "التقارير (Ctrl + Shift + R)");
            toolTip.SetToolTip(btn_About, "حول (Ctrl + Shift + I)");
            toolTip.SetToolTip(btn_ExitNavBar, "اغلاق");
            toolTip.SetToolTip(btn_MinNavBar, "تصغير النافذة");

            #endregion
        }

        #endregion


        #region Login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter Username", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter Password", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            User user = null;
            int i = 0;
            while (i < DataStorage.Users.Count && user == null)
            {
                User currentUser = DataStorage.Users[i];

                if (currentUser != null &&
                    currentUser.Username != null &&
                    currentUser.Password != null &&
                    currentUser.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                    currentUser.Password == password)
                {
                    user = currentUser;
                }

                i++;
            }

            if (user != null)
            {
                // حفظ المستخدم الحالي
                DataStorage.CurrentUser = user;

                // إعادة تعيين الأذونات (إخفاء الكل أولاً)
                permissions();

                // إظهار الواجهات حسب الدور
                string role = user.Role != null ? user.Role.ToLower() : "";

                if (role == "admin")
                {
                    btn_ProductManag.Visible = true;
                    btn_ManageCategories.Visible = true;
                    btn_POS.Visible = true;
                    btn_Report.Visible = true;
                    panel_Main.Visible = false;
                }
                else if (role == "cash1")
                {
                    btn_POS.Visible = true;
                    panel_Main.Visible = false;
                }
                else
                {
                    MessageBox.Show("Unknown role for this user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtUsername.Text = "";
                txtPassword.Text = "";
            }
            else
            {
                MessageBox.Show("This user does not exist", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Switch_Click(object sender, EventArgs e)
        {
            panel_Main.Visible = true;
            permissions();
        }

        #endregion

       
    }
}

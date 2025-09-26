using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Warehouse_Management_System
{
    public partial class InvoiceForm : Form
    {
        private List<CartItem> cartItems;
        private int invoiceNumber;
        private DateTime invoiceDate;
        private string customerName;


        private static int currentInvoiceNumber = 1000;

        public InvoiceForm(List<CartItem> cart, string customerName)
        {
            this.cartItems = cart;
            this.customerName = customerName;
            InitializeComponent();

            DataGridViewColumns();
            invoiceNumber = GenerateInvoiceNumber();
            invoiceDate = DateTime.Now;

            LoadInvoiceData();
            CalculateTotal();
            DisplayInvoiceInfo();
        }

        #region Methods

        private void DataGridViewColumns()
        {
            grt_Invoice.Columns.Clear();

            grt_Invoice.Columns.Add("ProductName", "Product");
            grt_Invoice.Columns.Add("Quantity", "Quantity");
            grt_Invoice.Columns.Add("UnitPrice", "Price");
            grt_Invoice.Columns.Add("TotalPrice", "Total Price");
        }

        private void LoadInvoiceData()
        {
            grt_Invoice.Rows.Clear();

            foreach (var item in cartItems)
            {
                grt_Invoice.Rows.Add(
                    item.Product.Name,
                    item.Quantity,
                    item.Product.SellingPrice.ToString("N0"),
                    item.TotalPrice.ToString("N0")
                );
            }
        }

        private void CalculateTotal()
        {
            decimal total = cartItems.Sum(item => item.TotalPrice);
            lblTotalAmount.Text = $"Total : {total:N0} $";
        }

        private void DisplayInvoiceInfo()
        {
            lblInvoiceNumber.Text = $"Invoice Number : {invoiceNumber}";
            lblInvoiceDate.Text = $"Invoice Date : {invoiceDate:yyyy/MM/dd} ( {invoiceDate:HH:mm} )";
            lblCustomerName.Text = $" Customer Name : {customerName}";

        }

        private int GenerateInvoiceNumber()
        {
            return currentInvoiceNumber++;
        }


        #endregion


        #region Print Invoice

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("There are no items in the invoice to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Do you want to print the invoice?", "Print Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {

                DataStorage.Invoices.Add(new Invoice
                {
                    InvoiceNumber = invoiceNumber,
                    CustomerName = customerName,
                    InvoiceDate = invoiceDate,
                    Items = new List<CartItem>(cartItems)
                });
                

                MessageBox.Show("The invoice has been sent to the printer !", "Print", MessageBoxButtons.OK, MessageBoxIcon.Information);

                cartItems.Clear();
                grt_Invoice.Rows.Clear();
                lblTotalAmount.Text = "Total : 0 $";

                this.Close();
            }
        }

        #endregion


        #region Navegation Bar
        private void btnExitNav_Click(object sender, EventArgs e)
        {
            this.Close();
            POSForm frm_pos = new POSForm();
            frm_pos.Show();
        }



        #endregion


        #region Control
        private void InvoiceForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F10 )
            {
                btnPrint.PerformClick();
                e.Handled = true;
            }
        }

        #endregion


        #region Load Form
        private void InvoiceForm_Load(object sender, EventArgs e)
        {
            #region Tool Tip

            toolTip1.SetToolTip(btnPrint, "طباعة الفاتورة (F10) ");

            #endregion
        }

        #endregion

    }
}

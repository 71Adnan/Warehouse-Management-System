namespace Warehouse_Management_System
{
    partial class frmProductManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmProductManagement));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbl_Quantity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbl_Price = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbl_Product = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.Product_Info = new Guna.UI2.WinForms.Guna2Panel();
            this.cmb_Category = new System.Windows.Forms.ComboBox();
            this.txt_Supplier = new Guna.UI2.WinForms.Guna2TextBox();
            this.lbl_Supplier = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbl_SellingPrice = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lbl_Category = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txt_ProductName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_SellingPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.txt_BuyingPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.num_Quantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.btn_About = new Guna.UI2.WinForms.Guna2Button();
            this.btn_POS = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Report = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ManageCategories = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Menu = new Guna.UI2.WinForms.Guna2Button();
            this.DragControlPM = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.panel_nav_bar = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_nav_bar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_MinNavBar = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ExitNavBar = new Guna.UI2.WinForms.Guna2Button();
            this.panelSideBar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnMain = new Guna.UI2.WinForms.Guna2Button();
            this.btn_frmProdducts = new Guna.UI2.WinForms.Guna2Button();
            this.btn_EditProduct = new Guna.UI2.WinForms.Guna2Button();
            this.btn_DeleteProduct = new Guna.UI2.WinForms.Guna2Button();
            this.grt_Product = new Guna.UI2.WinForms.Guna2DataGridView();
            this.BorderFromPM = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.Product_Operation = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_AddProduct = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Refresh = new Guna.UI2.WinForms.Guna2Button();
            this.Product_Info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_Quantity)).BeginInit();
            this.panel_nav_bar.SuspendLayout();
            this.panelSideBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grt_Product)).BeginInit();
            this.Product_Operation.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Quantity
            // 
            this.lbl_Quantity.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Quantity.Enabled = false;
            this.lbl_Quantity.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_Quantity.Location = new System.Drawing.Point(203, 317);
            this.lbl_Quantity.Name = "lbl_Quantity";
            this.lbl_Quantity.Size = new System.Drawing.Size(84, 34);
            this.lbl_Quantity.TabIndex = 8;
            this.lbl_Quantity.Text = "Quantity";
            // 
            // lbl_Price
            // 
            this.lbl_Price.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Price.Enabled = false;
            this.lbl_Price.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_Price.Location = new System.Drawing.Point(203, 149);
            this.lbl_Price.Name = "lbl_Price";
            this.lbl_Price.Size = new System.Drawing.Size(121, 34);
            this.lbl_Price.TabIndex = 8;
            this.lbl_Price.Text = "Buying Price";
            // 
            // lbl_Product
            // 
            this.lbl_Product.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Product.Enabled = false;
            this.lbl_Product.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_Product.Location = new System.Drawing.Point(203, 93);
            this.lbl_Product.Name = "lbl_Product";
            this.lbl_Product.Size = new System.Drawing.Size(76, 34);
            this.lbl_Product.TabIndex = 8;
            this.lbl_Product.Text = "Product";
            // 
            // Product_Info
            // 
            this.Product_Info.BackColor = System.Drawing.Color.Transparent;
            this.Product_Info.BorderRadius = 30;
            this.Product_Info.Controls.Add(this.cmb_Category);
            this.Product_Info.Controls.Add(this.txt_Supplier);
            this.Product_Info.Controls.Add(this.lbl_Quantity);
            this.Product_Info.Controls.Add(this.lbl_Supplier);
            this.Product_Info.Controls.Add(this.lbl_SellingPrice);
            this.Product_Info.Controls.Add(this.lbl_Price);
            this.Product_Info.Controls.Add(this.lbl_Product);
            this.Product_Info.Controls.Add(this.lbl_Category);
            this.Product_Info.Controls.Add(this.txt_ProductName);
            this.Product_Info.Controls.Add(this.txt_SellingPrice);
            this.Product_Info.Controls.Add(this.txt_BuyingPrice);
            this.Product_Info.Controls.Add(this.num_Quantity);
            this.Product_Info.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.Product_Info.Location = new System.Drawing.Point(933, 84);
            this.Product_Info.Name = "Product_Info";
            this.Product_Info.ShadowDecoration.BorderRadius = 30;
            this.Product_Info.ShadowDecoration.Depth = 5;
            this.Product_Info.ShadowDecoration.Enabled = true;
            this.Product_Info.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.Product_Info.Size = new System.Drawing.Size(329, 378);
            this.Product_Info.TabIndex = 13;
            this.Product_Info.TabStop = true;
            // 
            // cmb_Category
            // 
            this.cmb_Category.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmb_Category.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmb_Category.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cmb_Category.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.cmb_Category.ForeColor = System.Drawing.Color.Black;
            this.cmb_Category.FormattingEnabled = true;
            this.cmb_Category.Location = new System.Drawing.Point(26, 35);
            this.cmb_Category.Name = "cmb_Category";
            this.cmb_Category.Size = new System.Drawing.Size(165, 34);
            this.cmb_Category.TabIndex = 1;
            // 
            // txt_Supplier
            // 
            this.txt_Supplier.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_Supplier.DefaultText = "";
            this.txt_Supplier.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_Supplier.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_Supplier.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Supplier.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_Supplier.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Supplier.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.txt_Supplier.ForeColor = System.Drawing.Color.Black;
            this.txt_Supplier.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_Supplier.Location = new System.Drawing.Point(26, 261);
            this.txt_Supplier.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txt_Supplier.Name = "txt_Supplier";
            this.txt_Supplier.PlaceholderText = "";
            this.txt_Supplier.SelectedText = "";
            this.txt_Supplier.ShadowDecoration.BorderRadius = 15;
            this.txt_Supplier.ShadowDecoration.Depth = 6;
            this.txt_Supplier.ShadowDecoration.Enabled = true;
            this.txt_Supplier.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txt_Supplier.Size = new System.Drawing.Size(165, 36);
            this.txt_Supplier.TabIndex = 5;
            this.txt_Supplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Supplier
            // 
            this.lbl_Supplier.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Supplier.Enabled = false;
            this.lbl_Supplier.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_Supplier.Location = new System.Drawing.Point(203, 262);
            this.lbl_Supplier.Name = "lbl_Supplier";
            this.lbl_Supplier.Size = new System.Drawing.Size(80, 34);
            this.lbl_Supplier.TabIndex = 8;
            this.lbl_Supplier.Text = "Supplier";
            // 
            // lbl_SellingPrice
            // 
            this.lbl_SellingPrice.BackColor = System.Drawing.Color.Transparent;
            this.lbl_SellingPrice.Enabled = false;
            this.lbl_SellingPrice.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_SellingPrice.Location = new System.Drawing.Point(203, 205);
            this.lbl_SellingPrice.Name = "lbl_SellingPrice";
            this.lbl_SellingPrice.Size = new System.Drawing.Size(120, 34);
            this.lbl_SellingPrice.TabIndex = 8;
            this.lbl_SellingPrice.Text = "Selling Price";
            // 
            // lbl_Category
            // 
            this.lbl_Category.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Category.Enabled = false;
            this.lbl_Category.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_Category.Location = new System.Drawing.Point(203, 35);
            this.lbl_Category.Name = "lbl_Category";
            this.lbl_Category.Size = new System.Drawing.Size(85, 34);
            this.lbl_Category.TabIndex = 8;
            this.lbl_Category.Text = "Category";
            // 
            // txt_ProductName
            // 
            this.txt_ProductName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_ProductName.DefaultText = "";
            this.txt_ProductName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_ProductName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_ProductName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_ProductName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_ProductName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_ProductName.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.txt_ProductName.ForeColor = System.Drawing.Color.Black;
            this.txt_ProductName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_ProductName.Location = new System.Drawing.Point(26, 92);
            this.txt_ProductName.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txt_ProductName.Name = "txt_ProductName";
            this.txt_ProductName.PlaceholderText = "";
            this.txt_ProductName.SelectedText = "";
            this.txt_ProductName.ShadowDecoration.BorderRadius = 15;
            this.txt_ProductName.ShadowDecoration.Depth = 6;
            this.txt_ProductName.ShadowDecoration.Enabled = true;
            this.txt_ProductName.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txt_ProductName.Size = new System.Drawing.Size(165, 36);
            this.txt_ProductName.TabIndex = 2;
            this.txt_ProductName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_SellingPrice
            // 
            this.txt_SellingPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_SellingPrice.DefaultText = "";
            this.txt_SellingPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_SellingPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_SellingPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SellingPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_SellingPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SellingPrice.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.txt_SellingPrice.ForeColor = System.Drawing.Color.Black;
            this.txt_SellingPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_SellingPrice.Location = new System.Drawing.Point(26, 204);
            this.txt_SellingPrice.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txt_SellingPrice.Name = "txt_SellingPrice";
            this.txt_SellingPrice.PlaceholderText = "";
            this.txt_SellingPrice.SelectedText = "";
            this.txt_SellingPrice.ShadowDecoration.BorderRadius = 15;
            this.txt_SellingPrice.ShadowDecoration.Depth = 6;
            this.txt_SellingPrice.ShadowDecoration.Enabled = true;
            this.txt_SellingPrice.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txt_SellingPrice.Size = new System.Drawing.Size(165, 36);
            this.txt_SellingPrice.TabIndex = 4;
            this.txt_SellingPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_BuyingPrice
            // 
            this.txt_BuyingPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_BuyingPrice.DefaultText = "";
            this.txt_BuyingPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_BuyingPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_BuyingPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_BuyingPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_BuyingPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_BuyingPrice.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.txt_BuyingPrice.ForeColor = System.Drawing.Color.Black;
            this.txt_BuyingPrice.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_BuyingPrice.Location = new System.Drawing.Point(26, 148);
            this.txt_BuyingPrice.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txt_BuyingPrice.Name = "txt_BuyingPrice";
            this.txt_BuyingPrice.PlaceholderText = "";
            this.txt_BuyingPrice.SelectedText = "";
            this.txt_BuyingPrice.ShadowDecoration.BorderRadius = 15;
            this.txt_BuyingPrice.ShadowDecoration.Depth = 6;
            this.txt_BuyingPrice.ShadowDecoration.Enabled = true;
            this.txt_BuyingPrice.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txt_BuyingPrice.Size = new System.Drawing.Size(165, 36);
            this.txt_BuyingPrice.TabIndex = 3;
            this.txt_BuyingPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // num_Quantity
            // 
            this.num_Quantity.BackColor = System.Drawing.Color.Transparent;
            this.num_Quantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.num_Quantity.Font = new System.Drawing.Font("Consolas", 13.55F, System.Drawing.FontStyle.Bold);
            this.num_Quantity.Location = new System.Drawing.Point(26, 316);
            this.num_Quantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.num_Quantity.Name = "num_Quantity";
            this.num_Quantity.ShadowDecoration.BorderRadius = 15;
            this.num_Quantity.ShadowDecoration.Depth = 6;
            this.num_Quantity.ShadowDecoration.Enabled = true;
            this.num_Quantity.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.num_Quantity.Size = new System.Drawing.Size(165, 36);
            this.num_Quantity.TabIndex = 6;
            this.num_Quantity.TextOffset = new System.Drawing.Point(68, 0);
            this.num_Quantity.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.num_Quantity.UpDownButtonForeColor = System.Drawing.Color.White;
            this.num_Quantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btn_About
            // 
            this.btn_About.BackColor = System.Drawing.Color.Transparent;
            this.btn_About.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_About.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_About.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_About.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_About.FillColor = System.Drawing.Color.Transparent;
            this.btn_About.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_About.ForeColor = System.Drawing.Color.Black;
            this.btn_About.Image = ((System.Drawing.Image)(resources.GetObject("btn_About.Image")));
            this.btn_About.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_About.ImageOffset = new System.Drawing.Point(-3, 0);
            this.btn_About.ImageSize = new System.Drawing.Size(45, 45);
            this.btn_About.Location = new System.Drawing.Point(0, 615);
            this.btn_About.Name = "btn_About";
            this.btn_About.Size = new System.Drawing.Size(165, 65);
            this.btn_About.TabIndex = 16;
            this.btn_About.TabStop = false;
            this.btn_About.Text = "       About";
            this.btn_About.Click += new System.EventHandler(this.btn_About_Click);
            // 
            // btn_POS
            // 
            this.btn_POS.BackColor = System.Drawing.Color.Transparent;
            this.btn_POS.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_POS.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_POS.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_POS.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_POS.FillColor = System.Drawing.Color.Transparent;
            this.btn_POS.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_POS.ForeColor = System.Drawing.Color.Black;
            this.btn_POS.Image = ((System.Drawing.Image)(resources.GetObject("btn_POS.Image")));
            this.btn_POS.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_POS.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_POS.Location = new System.Drawing.Point(0, 160);
            this.btn_POS.Name = "btn_POS";
            this.btn_POS.Size = new System.Drawing.Size(165, 65);
            this.btn_POS.TabIndex = 11;
            this.btn_POS.TabStop = false;
            this.btn_POS.Text = "       POS";
            this.btn_POS.Click += new System.EventHandler(this.btn_POS_Click);
            // 
            // btn_Report
            // 
            this.btn_Report.BackColor = System.Drawing.Color.Transparent;
            this.btn_Report.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Report.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Report.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Report.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Report.FillColor = System.Drawing.Color.Transparent;
            this.btn_Report.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_Report.ForeColor = System.Drawing.Color.Black;
            this.btn_Report.Image = ((System.Drawing.Image)(resources.GetObject("btn_Report.Image")));
            this.btn_Report.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_Report.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_Report.Location = new System.Drawing.Point(0, 355);
            this.btn_Report.Name = "btn_Report";
            this.btn_Report.Size = new System.Drawing.Size(165, 65);
            this.btn_Report.TabIndex = 14;
            this.btn_Report.TabStop = false;
            this.btn_Report.Text = "        Report";
            this.btn_Report.Click += new System.EventHandler(this.btn_Report_Click);
            // 
            // btn_ManageCategories
            // 
            this.btn_ManageCategories.BackColor = System.Drawing.Color.Transparent;
            this.btn_ManageCategories.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ManageCategories.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ManageCategories.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ManageCategories.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ManageCategories.FillColor = System.Drawing.Color.Transparent;
            this.btn_ManageCategories.Font = new System.Drawing.Font("Winky Sans", 12.22641F, System.Drawing.FontStyle.Bold);
            this.btn_ManageCategories.ForeColor = System.Drawing.Color.Black;
            this.btn_ManageCategories.Image = ((System.Drawing.Image)(resources.GetObject("btn_ManageCategories.Image")));
            this.btn_ManageCategories.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_ManageCategories.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_ManageCategories.Location = new System.Drawing.Point(0, 290);
            this.btn_ManageCategories.Name = "btn_ManageCategories";
            this.btn_ManageCategories.ShadowDecoration.BorderRadius = 20;
            this.btn_ManageCategories.ShadowDecoration.Depth = 10;
            this.btn_ManageCategories.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_ManageCategories.Size = new System.Drawing.Size(165, 65);
            this.btn_ManageCategories.TabIndex = 13;
            this.btn_ManageCategories.TabStop = false;
            this.btn_ManageCategories.Text = "  Manage  Categories";
            this.btn_ManageCategories.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_ManageCategories.Click += new System.EventHandler(this.btn_ManageCategories_Click);
            // 
            // btn_Menu
            // 
            this.btn_Menu.BackColor = System.Drawing.Color.Transparent;
            this.btn_Menu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Menu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Menu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Menu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Menu.FillColor = System.Drawing.Color.Transparent;
            this.btn_Menu.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_Menu.ForeColor = System.Drawing.Color.Black;
            this.btn_Menu.Image = ((System.Drawing.Image)(resources.GetObject("btn_Menu.Image")));
            this.btn_Menu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_Menu.ImageSize = new System.Drawing.Size(35, 35);
            this.btn_Menu.Location = new System.Drawing.Point(0, 0);
            this.btn_Menu.Name = "btn_Menu";
            this.btn_Menu.Size = new System.Drawing.Size(165, 65);
            this.btn_Menu.TabIndex = 10;
            this.btn_Menu.TabStop = false;
            this.btn_Menu.Text = "        Menu";
            this.btn_Menu.Click += new System.EventHandler(this.btn_Menu_Click);
            // 
            // DragControlPM
            // 
            this.DragControlPM.DockIndicatorTransparencyValue = 0.6D;
            this.DragControlPM.TargetControl = this.panel_nav_bar;
            this.DragControlPM.TransparentWhileDrag = false;
            // 
            // panel_nav_bar
            // 
            this.panel_nav_bar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_nav_bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.panel_nav_bar.Controls.Add(this.lbl_nav_bar);
            this.panel_nav_bar.Controls.Add(this.btn_MinNavBar);
            this.panel_nav_bar.Controls.Add(this.btn_ExitNavBar);
            this.panel_nav_bar.Location = new System.Drawing.Point(0, 0);
            this.panel_nav_bar.Name = "panel_nav_bar";
            this.panel_nav_bar.Size = new System.Drawing.Size(1280, 40);
            this.panel_nav_bar.TabIndex = 11;
            // 
            // lbl_nav_bar
            // 
            this.lbl_nav_bar.BackColor = System.Drawing.Color.Transparent;
            this.lbl_nav_bar.Enabled = false;
            this.lbl_nav_bar.Font = new System.Drawing.Font("Winky Sans", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_nav_bar.Location = new System.Drawing.Point(12, 3);
            this.lbl_nav_bar.Name = "lbl_nav_bar";
            this.lbl_nav_bar.Size = new System.Drawing.Size(213, 34);
            this.lbl_nav_bar.TabIndex = 3;
            this.lbl_nav_bar.Text = "Products Management";
            // 
            // btn_MinNavBar
            // 
            this.btn_MinNavBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_MinNavBar.BackColor = System.Drawing.Color.Transparent;
            this.btn_MinNavBar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_MinNavBar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_MinNavBar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_MinNavBar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_MinNavBar.FillColor = System.Drawing.Color.Empty;
            this.btn_MinNavBar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_MinNavBar.ForeColor = System.Drawing.Color.White;
            this.btn_MinNavBar.Image = ((System.Drawing.Image)(resources.GetObject("btn_MinNavBar.Image")));
            this.btn_MinNavBar.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_MinNavBar.Location = new System.Drawing.Point(1180, 0);
            this.btn_MinNavBar.Name = "btn_MinNavBar";
            this.btn_MinNavBar.Size = new System.Drawing.Size(50, 40);
            this.btn_MinNavBar.TabIndex = 18;
            this.btn_MinNavBar.TabStop = false;
            this.btn_MinNavBar.UseTransparentBackground = true;
            this.btn_MinNavBar.Click += new System.EventHandler(this.btn_MinNavBar_Click);
            // 
            // btn_ExitNavBar
            // 
            this.btn_ExitNavBar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ExitNavBar.BackColor = System.Drawing.Color.Transparent;
            this.btn_ExitNavBar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ExitNavBar.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ExitNavBar.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ExitNavBar.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ExitNavBar.FillColor = System.Drawing.Color.Empty;
            this.btn_ExitNavBar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ExitNavBar.ForeColor = System.Drawing.Color.White;
            this.btn_ExitNavBar.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btn_ExitNavBar.Image = ((System.Drawing.Image)(resources.GetObject("btn_ExitNavBar.Image")));
            this.btn_ExitNavBar.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_ExitNavBar.Location = new System.Drawing.Point(1231, 0);
            this.btn_ExitNavBar.Name = "btn_ExitNavBar";
            this.btn_ExitNavBar.Size = new System.Drawing.Size(50, 40);
            this.btn_ExitNavBar.TabIndex = 17;
            this.btn_ExitNavBar.TabStop = false;
            this.btn_ExitNavBar.UseTransparentBackground = true;
            this.btn_ExitNavBar.Click += new System.EventHandler(this.btn_ExitNavBar_Click);
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.panelSideBar.Controls.Add(this.btnMain);
            this.panelSideBar.Controls.Add(this.btn_frmProdducts);
            this.panelSideBar.Controls.Add(this.btn_About);
            this.panelSideBar.Controls.Add(this.btn_POS);
            this.panelSideBar.Controls.Add(this.btn_Report);
            this.panelSideBar.Controls.Add(this.btn_ManageCategories);
            this.panelSideBar.Controls.Add(this.btn_Menu);
            this.panelSideBar.Location = new System.Drawing.Point(0, 40);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(60, 680);
            this.panelSideBar.TabIndex = 12;
            // 
            // btnMain
            // 
            this.btnMain.Animated = true;
            this.btnMain.BackColor = System.Drawing.Color.Transparent;
            this.btnMain.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMain.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMain.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMain.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMain.FillColor = System.Drawing.Color.Transparent;
            this.btnMain.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnMain.ForeColor = System.Drawing.Color.Black;
            this.btnMain.Image = ((System.Drawing.Image)(resources.GetObject("btnMain.Image")));
            this.btnMain.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMain.ImageSize = new System.Drawing.Size(40, 40);
            this.btnMain.Location = new System.Drawing.Point(0, 420);
            this.btnMain.Name = "btnMain";
            this.btnMain.Size = new System.Drawing.Size(165, 65);
            this.btnMain.TabIndex = 17;
            this.btnMain.TabStop = false;
            this.btnMain.Text = "   Main";
            this.btnMain.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // btn_frmProdducts
            // 
            this.btn_frmProdducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btn_frmProdducts.BackColor = System.Drawing.Color.Transparent;
            this.btn_frmProdducts.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_frmProdducts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_frmProdducts.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_frmProdducts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_frmProdducts.FillColor = System.Drawing.Color.Transparent;
            this.btn_frmProdducts.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_frmProdducts.ForeColor = System.Drawing.Color.Black;
            this.btn_frmProdducts.Image = ((System.Drawing.Image)(resources.GetObject("btn_frmProdducts.Image")));
            this.btn_frmProdducts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_frmProdducts.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_frmProdducts.Location = new System.Drawing.Point(0, 225);
            this.btn_frmProdducts.Name = "btn_frmProdducts";
            this.btn_frmProdducts.Size = new System.Drawing.Size(165, 65);
            this.btn_frmProdducts.TabIndex = 12;
            this.btn_frmProdducts.TabStop = false;
            this.btn_frmProdducts.Text = "   Product";
            this.btn_frmProdducts.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btn_EditProduct
            // 
            this.btn_EditProduct.BackColor = System.Drawing.Color.Transparent;
            this.btn_EditProduct.BorderRadius = 10;
            this.btn_EditProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_EditProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_EditProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_EditProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_EditProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_EditProduct.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btn_EditProduct.ForeColor = System.Drawing.Color.White;
            this.btn_EditProduct.Location = new System.Drawing.Point(83, 81);
            this.btn_EditProduct.Name = "btn_EditProduct";
            this.btn_EditProduct.ShadowDecoration.BorderRadius = 20;
            this.btn_EditProduct.ShadowDecoration.Depth = 10;
            this.btn_EditProduct.ShadowDecoration.Enabled = true;
            this.btn_EditProduct.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_EditProduct.Size = new System.Drawing.Size(180, 45);
            this.btn_EditProduct.TabIndex = 8;
            this.btn_EditProduct.TabStop = false;
            this.btn_EditProduct.Text = "Edit";
            this.btn_EditProduct.Click += new System.EventHandler(this.btn_EditProduct_Click);
            // 
            // btn_DeleteProduct
            // 
            this.btn_DeleteProduct.BackColor = System.Drawing.Color.Transparent;
            this.btn_DeleteProduct.BorderRadius = 10;
            this.btn_DeleteProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_DeleteProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_DeleteProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_DeleteProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_DeleteProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_DeleteProduct.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btn_DeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btn_DeleteProduct.Location = new System.Drawing.Point(83, 144);
            this.btn_DeleteProduct.Name = "btn_DeleteProduct";
            this.btn_DeleteProduct.ShadowDecoration.BorderRadius = 20;
            this.btn_DeleteProduct.ShadowDecoration.Depth = 10;
            this.btn_DeleteProduct.ShadowDecoration.Enabled = true;
            this.btn_DeleteProduct.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_DeleteProduct.Size = new System.Drawing.Size(180, 45);
            this.btn_DeleteProduct.TabIndex = 9;
            this.btn_DeleteProduct.TabStop = false;
            this.btn_DeleteProduct.Text = "Delete";
            this.btn_DeleteProduct.Click += new System.EventHandler(this.btn_DeleteProduct_Click);
            // 
            // grt_Product
            // 
            this.grt_Product.AllowUserToAddRows = false;
            this.grt_Product.AllowUserToDeleteRows = false;
            this.grt_Product.AllowUserToResizeColumns = false;
            this.grt_Product.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            this.grt_Product.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grt_Product.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.grt_Product.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(1, 1, 1, 2);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grt_Product.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grt_Product.ColumnHeadersHeight = 25;
            this.grt_Product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grt_Product.DefaultCellStyle = dataGridViewCellStyle3;
            this.grt_Product.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.grt_Product.Location = new System.Drawing.Point(171, 85);
            this.grt_Product.MultiSelect = false;
            this.grt_Product.Name = "grt_Product";
            this.grt_Product.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Consolas", 10.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grt_Product.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grt_Product.RowHeadersVisible = false;
            this.grt_Product.RowHeadersWidth = 45;
            this.grt_Product.Size = new System.Drawing.Size(744, 580);
            this.grt_Product.TabIndex = 14;
            this.grt_Product.TabStop = false;
            this.grt_Product.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Blue;
            this.grt_Product.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            this.grt_Product.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.grt_Product.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.grt_Product.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.grt_Product.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.grt_Product.ThemeStyle.BackColor = System.Drawing.Color.Gainsboro;
            this.grt_Product.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.grt_Product.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            this.grt_Product.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grt_Product.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            this.grt_Product.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.grt_Product.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.grt_Product.ThemeStyle.HeaderStyle.Height = 25;
            this.grt_Product.ThemeStyle.ReadOnly = true;
            this.grt_Product.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.grt_Product.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grt_Product.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold);
            this.grt_Product.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.grt_Product.ThemeStyle.RowsStyle.Height = 22;
            this.grt_Product.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            this.grt_Product.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.grt_Product.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grt_Product_CellClick);
            // 
            // BorderFromPM
            // 
            this.BorderFromPM.AnimateWindow = true;
            this.BorderFromPM.AnimationInterval = 100;
            this.BorderFromPM.BorderRadius = 20;
            this.BorderFromPM.ContainerControl = this;
            this.BorderFromPM.DockIndicatorColor = System.Drawing.Color.Black;
            this.BorderFromPM.DockIndicatorTransparencyValue = 0.5D;
            this.BorderFromPM.DragForm = false;
            this.BorderFromPM.ResizeForm = false;
            this.BorderFromPM.TransparentWhileDrag = true;
            // 
            // Product_Operation
            // 
            this.Product_Operation.BackColor = System.Drawing.Color.Transparent;
            this.Product_Operation.BorderRadius = 30;
            this.Product_Operation.Controls.Add(this.btn_EditProduct);
            this.Product_Operation.Controls.Add(this.btn_DeleteProduct);
            this.Product_Operation.Controls.Add(this.btn_AddProduct);
            this.Product_Operation.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.Product_Operation.Location = new System.Drawing.Point(933, 484);
            this.Product_Operation.Name = "Product_Operation";
            this.Product_Operation.ShadowDecoration.BorderRadius = 30;
            this.Product_Operation.ShadowDecoration.Depth = 5;
            this.Product_Operation.ShadowDecoration.Enabled = true;
            this.Product_Operation.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.Product_Operation.Size = new System.Drawing.Size(329, 209);
            this.Product_Operation.TabIndex = 15;
            // 
            // btn_AddProduct
            // 
            this.btn_AddProduct.BackColor = System.Drawing.Color.Transparent;
            this.btn_AddProduct.BorderRadius = 10;
            this.btn_AddProduct.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_AddProduct.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_AddProduct.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_AddProduct.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_AddProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_AddProduct.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_AddProduct.ForeColor = System.Drawing.Color.White;
            this.btn_AddProduct.Location = new System.Drawing.Point(83, 17);
            this.btn_AddProduct.Name = "btn_AddProduct";
            this.btn_AddProduct.ShadowDecoration.BorderRadius = 20;
            this.btn_AddProduct.ShadowDecoration.Depth = 10;
            this.btn_AddProduct.ShadowDecoration.Enabled = true;
            this.btn_AddProduct.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_AddProduct.Size = new System.Drawing.Size(180, 45);
            this.btn_AddProduct.TabIndex = 7;
            this.btn_AddProduct.TabStop = false;
            this.btn_AddProduct.Text = "ADD";
            this.btn_AddProduct.Click += new System.EventHandler(this.btn_AddProduct_Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.Color.Transparent;
            this.btn_Refresh.BorderRadius = 10;
            this.btn_Refresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Refresh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Refresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Refresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Refresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_Refresh.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.White;
            this.btn_Refresh.Image = ((System.Drawing.Image)(resources.GetObject("btn_Refresh.Image")));
            this.btn_Refresh.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_Refresh.Location = new System.Drawing.Point(933, 40);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.ShadowDecoration.BorderRadius = 20;
            this.btn_Refresh.ShadowDecoration.Depth = 10;
            this.btn_Refresh.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_Refresh.Size = new System.Drawing.Size(53, 38);
            this.btn_Refresh.TabIndex = 7;
            this.btn_Refresh.TabStop = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // frmProductManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.Product_Operation);
            this.Controls.Add(this.Product_Info);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.panel_nav_bar);
            this.Controls.Add(this.grt_Product);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmProductManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Product Management";
            this.Load += new System.EventHandler(this.frmProductManagement_Load);
            this.Product_Info.ResumeLayout(false);
            this.Product_Info.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.num_Quantity)).EndInit();
            this.panel_nav_bar.ResumeLayout(false);
            this.panel_nav_bar.PerformLayout();
            this.panelSideBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grt_Product)).EndInit();
            this.Product_Operation.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Quantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Price;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Product;
        private Guna.UI2.WinForms.Guna2Panel Product_Info;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Category;
        private Guna.UI2.WinForms.Guna2TextBox txt_ProductName;
        private Guna.UI2.WinForms.Guna2TextBox txt_BuyingPrice;
        private Guna.UI2.WinForms.Guna2NumericUpDown num_Quantity;
        private Guna.UI2.WinForms.Guna2Button btn_About;
        private Guna.UI2.WinForms.Guna2Button btn_POS;
        private Guna.UI2.WinForms.Guna2Button btn_Report;
        private Guna.UI2.WinForms.Guna2Button btn_ManageCategories;
        private Guna.UI2.WinForms.Guna2Button btn_Menu;
        private Guna.UI2.WinForms.Guna2DragControl DragControlPM;
        private Guna.UI2.WinForms.Guna2Panel panel_nav_bar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nav_bar;
        private Guna.UI2.WinForms.Guna2Button btn_MinNavBar;
        private Guna.UI2.WinForms.Guna2Button btn_ExitNavBar;
        private Guna.UI2.WinForms.Guna2Panel panelSideBar;
        private Guna.UI2.WinForms.Guna2Button btn_EditProduct;
        private Guna.UI2.WinForms.Guna2Button btn_DeleteProduct;
        private Guna.UI2.WinForms.Guna2TextBox txt_SellingPrice;
        private Guna.UI2.WinForms.Guna2TextBox txt_Supplier;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Supplier;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_SellingPrice;
        private Guna.UI2.WinForms.Guna2DataGridView grt_Product;
        private System.Windows.Forms.ComboBox cmb_Category;
        private Guna.UI2.WinForms.Guna2Button btn_frmProdducts;
        private Guna.UI2.WinForms.Guna2BorderlessForm BorderFromPM;
        private System.Windows.Forms.ToolTip toolTip;
        private Guna.UI2.WinForms.Guna2Panel Product_Operation;
        private Guna.UI2.WinForms.Guna2Button btn_AddProduct;
        private Guna.UI2.WinForms.Guna2Button btnMain;
        private Guna.UI2.WinForms.Guna2Button btn_Refresh;
    }
}
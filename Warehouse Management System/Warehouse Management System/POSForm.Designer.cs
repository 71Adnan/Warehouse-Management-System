namespace Warehouse_Management_System
{
    partial class POSForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(POSForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel_nav_bar = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_nav_bar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_MinNav = new Guna.UI2.WinForms.Guna2Button();
            this.btn_exit_nav = new Guna.UI2.WinForms.Guna2Button();
            this.numQuantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblProductQuantity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lblProduct = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.panel_AddProduct = new Guna.UI2.WinForms.Guna2Panel();
            this.txtCustomerName = new Guna.UI2.WinForms.Guna2TextBox();
            this.cmbProducts = new System.Windows.Forms.ComboBox();
            this.lblCutomerName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnPrintInvoice = new Guna.UI2.WinForms.Guna2Button();
            this.grtCart = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelOperation = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDelete = new Guna.UI2.WinForms.Guna2Button();
            this.btnAdd = new Guna.UI2.WinForms.Guna2Button();
            this.btnEdit = new Guna.UI2.WinForms.Guna2Button();
            this.panel_SlideBar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnProdducts = new Guna.UI2.WinForms.Guna2Button();
            this.btnAbout = new Guna.UI2.WinForms.Guna2Button();
            this.btnMain = new Guna.UI2.WinForms.Guna2Button();
            this.btnPOS = new Guna.UI2.WinForms.Guna2Button();
            this.btnReport = new Guna.UI2.WinForms.Guna2Button();
            this.btnCategories = new Guna.UI2.WinForms.Guna2Button();
            this.btnMenu = new Guna.UI2.WinForms.Guna2Button();
            this.BordarFormPOS = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.DragControlPOS = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.panel_nav_bar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.panel_AddProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grtCart)).BeginInit();
            this.panelOperation.SuspendLayout();
            this.panel_SlideBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_nav_bar
            // 
            this.panel_nav_bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_nav_bar.Controls.Add(this.lbl_nav_bar);
            this.panel_nav_bar.Controls.Add(this.btn_MinNav);
            this.panel_nav_bar.Controls.Add(this.btn_exit_nav);
            this.panel_nav_bar.Location = new System.Drawing.Point(0, 0);
            this.panel_nav_bar.Name = "panel_nav_bar";
            this.panel_nav_bar.Size = new System.Drawing.Size(1280, 40);
            this.panel_nav_bar.TabIndex = 7;
            // 
            // lbl_nav_bar
            // 
            this.lbl_nav_bar.BackColor = System.Drawing.Color.Transparent;
            this.lbl_nav_bar.Enabled = false;
            this.lbl_nav_bar.Font = new System.Drawing.Font("Winky Sans", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lbl_nav_bar.Location = new System.Drawing.Point(12, 3);
            this.lbl_nav_bar.Name = "lbl_nav_bar";
            this.lbl_nav_bar.Size = new System.Drawing.Size(108, 34);
            this.lbl_nav_bar.TabIndex = 3;
            this.lbl_nav_bar.Text = "Sales (POS)";
            // 
            // btn_MinNav
            // 
            this.btn_MinNav.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_MinNav.BackColor = System.Drawing.Color.Transparent;
            this.btn_MinNav.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_MinNav.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_MinNav.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_MinNav.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_MinNav.FillColor = System.Drawing.Color.Empty;
            this.btn_MinNav.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_MinNav.ForeColor = System.Drawing.Color.White;
            this.btn_MinNav.Image = ((System.Drawing.Image)(resources.GetObject("btn_MinNav.Image")));
            this.btn_MinNav.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_MinNav.Location = new System.Drawing.Point(1180, 0);
            this.btn_MinNav.Name = "btn_MinNav";
            this.btn_MinNav.Size = new System.Drawing.Size(50, 40);
            this.btn_MinNav.TabIndex = 1;
            this.btn_MinNav.TabStop = false;
            this.btn_MinNav.UseTransparentBackground = true;
            this.btn_MinNav.Click += new System.EventHandler(this.Btn_Minimize_Nav_Click_1);
            // 
            // btn_exit_nav
            // 
            this.btn_exit_nav.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_exit_nav.BackColor = System.Drawing.Color.Transparent;
            this.btn_exit_nav.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_exit_nav.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_exit_nav.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_exit_nav.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_exit_nav.FillColor = System.Drawing.Color.Empty;
            this.btn_exit_nav.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_exit_nav.ForeColor = System.Drawing.Color.White;
            this.btn_exit_nav.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btn_exit_nav.Image = ((System.Drawing.Image)(resources.GetObject("btn_exit_nav.Image")));
            this.btn_exit_nav.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_exit_nav.Location = new System.Drawing.Point(1231, 0);
            this.btn_exit_nav.Name = "btn_exit_nav";
            this.btn_exit_nav.Size = new System.Drawing.Size(50, 40);
            this.btn_exit_nav.TabIndex = 1;
            this.btn_exit_nav.TabStop = false;
            this.btn_exit_nav.UseTransparentBackground = true;
            this.btn_exit_nav.Click += new System.EventHandler(this.btn_exit_nav_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.BackColor = System.Drawing.Color.Transparent;
            this.numQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numQuantity.Font = new System.Drawing.Font("Consolas", 13.55F, System.Drawing.FontStyle.Bold);
            this.numQuantity.Location = new System.Drawing.Point(26, 183);
            this.numQuantity.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.ShadowDecoration.BorderRadius = 15;
            this.numQuantity.ShadowDecoration.Depth = 6;
            this.numQuantity.ShadowDecoration.Enabled = true;
            this.numQuantity.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.numQuantity.Size = new System.Drawing.Size(165, 36);
            this.numQuantity.TabIndex = 2;
            this.numQuantity.TextOffset = new System.Drawing.Point(68, 0);
            this.numQuantity.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.numQuantity.UpDownButtonForeColor = System.Drawing.Color.White;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblProductQuantity
            // 
            this.lblProductQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lblProductQuantity.Enabled = false;
            this.lblProductQuantity.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lblProductQuantity.Location = new System.Drawing.Point(209, 184);
            this.lblProductQuantity.Name = "lblProductQuantity";
            this.lblProductQuantity.Size = new System.Drawing.Size(84, 34);
            this.lblProductQuantity.TabIndex = 1;
            this.lblProductQuantity.Text = "Quantity";
            // 
            // lblProduct
            // 
            this.lblProduct.BackColor = System.Drawing.Color.Transparent;
            this.lblProduct.Enabled = false;
            this.lblProduct.Font = new System.Drawing.Font("Winky Sans SemiBold", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.Location = new System.Drawing.Point(209, 119);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(79, 36);
            this.lblProduct.TabIndex = 1;
            this.lblProduct.Text = "Product";
            // 
            // panel_AddProduct
            // 
            this.panel_AddProduct.BackColor = System.Drawing.Color.Transparent;
            this.panel_AddProduct.BorderColor = System.Drawing.Color.Transparent;
            this.panel_AddProduct.BorderRadius = 30;
            this.panel_AddProduct.Controls.Add(this.txtCustomerName);
            this.panel_AddProduct.Controls.Add(this.cmbProducts);
            this.panel_AddProduct.Controls.Add(this.numQuantity);
            this.panel_AddProduct.Controls.Add(this.lblProductQuantity);
            this.panel_AddProduct.Controls.Add(this.lblCutomerName);
            this.panel_AddProduct.Controls.Add(this.lblProduct);
            this.panel_AddProduct.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_AddProduct.Location = new System.Drawing.Point(904, 84);
            this.panel_AddProduct.Name = "panel_AddProduct";
            this.panel_AddProduct.ShadowDecoration.BorderRadius = 30;
            this.panel_AddProduct.ShadowDecoration.Depth = 5;
            this.panel_AddProduct.ShadowDecoration.Enabled = true;
            this.panel_AddProduct.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.panel_AddProduct.Size = new System.Drawing.Size(320, 263);
            this.panel_AddProduct.TabIndex = 10;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustomerName.DefaultText = "";
            this.txtCustomerName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustomerName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustomerName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustomerName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustomerName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustomerName.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.txtCustomerName.ForeColor = System.Drawing.Color.Black;
            this.txtCustomerName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustomerName.Location = new System.Drawing.Point(26, 32);
            this.txtCustomerName.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.PlaceholderText = "";
            this.txtCustomerName.SelectedText = "";
            this.txtCustomerName.ShadowDecoration.BorderRadius = 15;
            this.txtCustomerName.ShadowDecoration.Depth = 6;
            this.txtCustomerName.ShadowDecoration.Enabled = true;
            this.txtCustomerName.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txtCustomerName.Size = new System.Drawing.Size(165, 36);
            this.txtCustomerName.TabIndex = 3;
            this.txtCustomerName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cmbProducts
            // 
            this.cmbProducts.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbProducts.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbProducts.BackColor = System.Drawing.Color.White;
            this.cmbProducts.Font = new System.Drawing.Font("Consolas", 16.55F, System.Drawing.FontStyle.Bold);
            this.cmbProducts.ForeColor = System.Drawing.Color.Black;
            this.cmbProducts.FormattingEnabled = true;
            this.cmbProducts.Location = new System.Drawing.Point(26, 118);
            this.cmbProducts.MaxDropDownItems = 5;
            this.cmbProducts.Name = "cmbProducts";
            this.cmbProducts.Size = new System.Drawing.Size(165, 34);
            this.cmbProducts.TabIndex = 1;
            // 
            // lblCutomerName
            // 
            this.lblCutomerName.BackColor = System.Drawing.Color.Transparent;
            this.lblCutomerName.Enabled = false;
            this.lblCutomerName.Font = new System.Drawing.Font("Winky Sans SemiBold", 16.30189F, System.Drawing.FontStyle.Bold);
            this.lblCutomerName.Location = new System.Drawing.Point(209, 32);
            this.lblCutomerName.Name = "lblCutomerName";
            this.lblCutomerName.Size = new System.Drawing.Size(91, 34);
            this.lblCutomerName.TabIndex = 1;
            this.lblCutomerName.Text = "Customer";
            // 
            // btnPrintInvoice
            // 
            this.btnPrintInvoice.Animated = true;
            this.btnPrintInvoice.BackColor = System.Drawing.Color.Transparent;
            this.btnPrintInvoice.BorderRadius = 10;
            this.btnPrintInvoice.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintInvoice.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPrintInvoice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPrintInvoice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPrintInvoice.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(100)))), ((int)(((byte)(52)))));
            this.btnPrintInvoice.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnPrintInvoice.ForeColor = System.Drawing.Color.White;
            this.btnPrintInvoice.Location = new System.Drawing.Point(37, 237);
            this.btnPrintInvoice.Name = "btnPrintInvoice";
            this.btnPrintInvoice.ShadowDecoration.BorderRadius = 20;
            this.btnPrintInvoice.ShadowDecoration.Depth = 10;
            this.btnPrintInvoice.ShadowDecoration.Enabled = true;
            this.btnPrintInvoice.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btnPrintInvoice.Size = new System.Drawing.Size(250, 50);
            this.btnPrintInvoice.TabIndex = 5;
            this.btnPrintInvoice.TabStop = false;
            this.btnPrintInvoice.Text = "Print Invoice";
            this.btnPrintInvoice.Click += new System.EventHandler(this.btnPrintInvoice_Click);
            // 
            // grtCart
            // 
            this.grtCart.AllowUserToAddRows = false;
            this.grtCart.AllowUserToDeleteRows = false;
            this.grtCart.AllowUserToResizeColumns = false;
            this.grtCart.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grtCart.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grtCart.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.grtCart.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Consolas", 13.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grtCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grtCart.ColumnHeadersHeight = 25;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Consolas", 12.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grtCart.DefaultCellStyle = dataGridViewCellStyle3;
            this.grtCart.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.grtCart.Location = new System.Drawing.Point(170, 85);
            this.grtCart.MultiSelect = false;
            this.grtCart.Name = "grtCart";
            this.grtCart.ReadOnly = true;
            this.grtCart.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Consolas", 12.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grtCart.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grtCart.RowHeadersVisible = false;
            this.grtCart.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Consolas", 12.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grtCart.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.grtCart.Size = new System.Drawing.Size(700, 580);
            this.grtCart.TabIndex = 9;
            this.grtCart.TabStop = false;
            this.grtCart.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Blue;
            this.grtCart.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(223)))), ((int)(((byte)(251)))));
            this.grtCart.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.grtCart.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.grtCart.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.grtCart.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.grtCart.ThemeStyle.BackColor = System.Drawing.Color.Gainsboro;
            this.grtCart.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(222)))), ((int)(((byte)(251)))));
            this.grtCart.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(150)))), ((int)(((byte)(242)))));
            this.grtCart.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.grtCart.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grtCart.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.grtCart.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grtCart.ThemeStyle.HeaderStyle.Height = 25;
            this.grtCart.ThemeStyle.ReadOnly = true;
            this.grtCart.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(233)))), ((int)(((byte)(252)))));
            this.grtCart.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grtCart.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grtCart.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black;
            this.grtCart.ThemeStyle.RowsStyle.Height = 22;
            this.grtCart.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(185)))), ((int)(((byte)(246)))));
            this.grtCart.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.grtCart.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grtCart_CellContentClick);
            // 
            // panelOperation
            // 
            this.panelOperation.BackColor = System.Drawing.Color.Transparent;
            this.panelOperation.BorderColor = System.Drawing.Color.Transparent;
            this.panelOperation.BorderRadius = 30;
            this.panelOperation.Controls.Add(this.btnDelete);
            this.panelOperation.Controls.Add(this.btnAdd);
            this.panelOperation.Controls.Add(this.btnPrintInvoice);
            this.panelOperation.Controls.Add(this.btnEdit);
            this.panelOperation.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panelOperation.Location = new System.Drawing.Point(904, 368);
            this.panelOperation.Name = "panelOperation";
            this.panelOperation.ShadowDecoration.BorderRadius = 30;
            this.panelOperation.ShadowDecoration.Depth = 5;
            this.panelOperation.ShadowDecoration.Enabled = true;
            this.panelOperation.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.panelOperation.Size = new System.Drawing.Size(320, 308);
            this.panelOperation.TabIndex = 6;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDelete.BorderRadius = 10;
            this.btnDelete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDelete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDelete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDelete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btnDelete.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(72, 168);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.ShadowDecoration.BorderRadius = 20;
            this.btnDelete.ShadowDecoration.Depth = 10;
            this.btnDelete.ShadowDecoration.Enabled = true;
            this.btnDelete.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btnDelete.Size = new System.Drawing.Size(180, 45);
            this.btnDelete.TabIndex = 0;
            this.btnDelete.TabStop = false;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAdd.BorderRadius = 10;
            this.btnAdd.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAdd.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAdd.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAdd.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btnAdd.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(72, 22);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.ShadowDecoration.BorderRadius = 20;
            this.btnAdd.ShadowDecoration.Depth = 10;
            this.btnAdd.ShadowDecoration.Enabled = true;
            this.btnAdd.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btnAdd.Size = new System.Drawing.Size(180, 45);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.TabStop = false;
            this.btnAdd.Text = "ADD";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnEdit.BorderRadius = 10;
            this.btnEdit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnEdit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnEdit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnEdit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btnEdit.Font = new System.Drawing.Font("Winky Sans Medium", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(72, 95);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.ShadowDecoration.BorderRadius = 20;
            this.btnEdit.ShadowDecoration.Depth = 10;
            this.btnEdit.ShadowDecoration.Enabled = true;
            this.btnEdit.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btnEdit.Size = new System.Drawing.Size(180, 45);
            this.btnEdit.TabIndex = 0;
            this.btnEdit.TabStop = false;
            this.btnEdit.Text = "Edit";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // panel_SlideBar
            // 
            this.panel_SlideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.panel_SlideBar.Controls.Add(this.btnProdducts);
            this.panel_SlideBar.Controls.Add(this.btnAbout);
            this.panel_SlideBar.Controls.Add(this.btnMain);
            this.panel_SlideBar.Controls.Add(this.btnPOS);
            this.panel_SlideBar.Controls.Add(this.btnReport);
            this.panel_SlideBar.Controls.Add(this.btnCategories);
            this.panel_SlideBar.Controls.Add(this.btnMenu);
            this.panel_SlideBar.Location = new System.Drawing.Point(0, 40);
            this.panel_SlideBar.Name = "panel_SlideBar";
            this.panel_SlideBar.Size = new System.Drawing.Size(60, 680);
            this.panel_SlideBar.TabIndex = 13;
            // 
            // btnProdducts
            // 
            this.btnProdducts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnProdducts.Animated = true;
            this.btnProdducts.BackColor = System.Drawing.Color.Transparent;
            this.btnProdducts.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnProdducts.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnProdducts.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnProdducts.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnProdducts.FillColor = System.Drawing.Color.Transparent;
            this.btnProdducts.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnProdducts.ForeColor = System.Drawing.Color.Black;
            this.btnProdducts.Image = ((System.Drawing.Image)(resources.GetObject("btnProdducts.Image")));
            this.btnProdducts.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProdducts.ImageSize = new System.Drawing.Size(40, 40);
            this.btnProdducts.Location = new System.Drawing.Point(0, 225);
            this.btnProdducts.Name = "btnProdducts";
            this.btnProdducts.Size = new System.Drawing.Size(165, 65);
            this.btnProdducts.TabIndex = 8;
            this.btnProdducts.TabStop = false;
            this.btnProdducts.Text = "   Product";
            this.btnProdducts.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnProdducts.Click += new System.EventHandler(this.btnProdducts_Click);
            // 
            // btnAbout
            // 
            this.btnAbout.Animated = true;
            this.btnAbout.BackColor = System.Drawing.Color.Transparent;
            this.btnAbout.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAbout.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAbout.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAbout.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAbout.FillColor = System.Drawing.Color.Transparent;
            this.btnAbout.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnAbout.ForeColor = System.Drawing.Color.Black;
            this.btnAbout.Image = ((System.Drawing.Image)(resources.GetObject("btnAbout.Image")));
            this.btnAbout.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAbout.ImageOffset = new System.Drawing.Point(-3, 0);
            this.btnAbout.ImageSize = new System.Drawing.Size(45, 45);
            this.btnAbout.Location = new System.Drawing.Point(0, 615);
            this.btnAbout.Name = "btnAbout";
            this.btnAbout.Size = new System.Drawing.Size(165, 65);
            this.btnAbout.TabIndex = 4;
            this.btnAbout.TabStop = false;
            this.btnAbout.Text = "       About";
            this.btnAbout.Click += new System.EventHandler(this.btnAbout_Click);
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
            this.btnMain.TabIndex = 4;
            this.btnMain.TabStop = false;
            this.btnMain.Text = "   Main";
            this.btnMain.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            // 
            // btnPOS
            // 
            this.btnPOS.Animated = true;
            this.btnPOS.BackColor = System.Drawing.Color.Transparent;
            this.btnPOS.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPOS.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPOS.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPOS.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPOS.FillColor = System.Drawing.Color.Transparent;
            this.btnPOS.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnPOS.ForeColor = System.Drawing.Color.Black;
            this.btnPOS.Image = ((System.Drawing.Image)(resources.GetObject("btnPOS.Image")));
            this.btnPOS.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnPOS.ImageSize = new System.Drawing.Size(40, 40);
            this.btnPOS.Location = new System.Drawing.Point(0, 160);
            this.btnPOS.Name = "btnPOS";
            this.btnPOS.Size = new System.Drawing.Size(165, 65);
            this.btnPOS.TabIndex = 4;
            this.btnPOS.TabStop = false;
            this.btnPOS.Text = "       POS";
            // 
            // btnReport
            // 
            this.btnReport.Animated = true;
            this.btnReport.BackColor = System.Drawing.Color.Transparent;
            this.btnReport.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnReport.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnReport.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnReport.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnReport.FillColor = System.Drawing.Color.Transparent;
            this.btnReport.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnReport.ForeColor = System.Drawing.Color.Black;
            this.btnReport.Image = ((System.Drawing.Image)(resources.GetObject("btnReport.Image")));
            this.btnReport.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnReport.ImageSize = new System.Drawing.Size(40, 40);
            this.btnReport.Location = new System.Drawing.Point(0, 355);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(165, 65);
            this.btnReport.TabIndex = 4;
            this.btnReport.TabStop = false;
            this.btnReport.Text = "        Report";
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.Animated = true;
            this.btnCategories.BackColor = System.Drawing.Color.Transparent;
            this.btnCategories.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCategories.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCategories.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCategories.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCategories.FillColor = System.Drawing.Color.Transparent;
            this.btnCategories.Font = new System.Drawing.Font("Winky Sans", 12.22641F, System.Drawing.FontStyle.Bold);
            this.btnCategories.ForeColor = System.Drawing.Color.Black;
            this.btnCategories.Image = ((System.Drawing.Image)(resources.GetObject("btnCategories.Image")));
            this.btnCategories.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCategories.ImageSize = new System.Drawing.Size(50, 50);
            this.btnCategories.Location = new System.Drawing.Point(0, 290);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.ShadowDecoration.BorderRadius = 20;
            this.btnCategories.ShadowDecoration.Depth = 10;
            this.btnCategories.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btnCategories.Size = new System.Drawing.Size(165, 65);
            this.btnCategories.TabIndex = 7;
            this.btnCategories.TabStop = false;
            this.btnCategories.Text = "  Manage  Categories";
            this.btnCategories.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Animated = true;
            this.btnMenu.BackColor = System.Drawing.Color.Transparent;
            this.btnMenu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMenu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMenu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMenu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMenu.FillColor = System.Drawing.Color.Transparent;
            this.btnMenu.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.Black;
            this.btnMenu.Image = ((System.Drawing.Image)(resources.GetObject("btnMenu.Image")));
            this.btnMenu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMenu.ImageSize = new System.Drawing.Size(35, 35);
            this.btnMenu.Location = new System.Drawing.Point(0, 0);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(165, 65);
            this.btnMenu.TabIndex = 4;
            this.btnMenu.TabStop = false;
            this.btnMenu.Text = "        Menu";
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // BordarFormPOS
            // 
            this.BordarFormPOS.AnimateWindow = true;
            this.BordarFormPOS.AnimationInterval = 100;
            this.BordarFormPOS.BorderRadius = 20;
            this.BordarFormPOS.ContainerControl = this;
            this.BordarFormPOS.DockIndicatorColor = System.Drawing.Color.Black;
            this.BordarFormPOS.DockIndicatorTransparencyValue = 0.5D;
            this.BordarFormPOS.DragForm = false;
            this.BordarFormPOS.ResizeForm = false;
            this.BordarFormPOS.TransparentWhileDrag = true;
            // 
            // DragControlPOS
            // 
            this.DragControlPOS.DockIndicatorTransparencyValue = 0.6D;
            this.DragControlPOS.TargetControl = this.panel_nav_bar;
            this.DragControlPOS.UseTransparentDrag = true;
            // 
            // POSForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panel_SlideBar);
            this.Controls.Add(this.panelOperation);
            this.Controls.Add(this.panel_AddProduct);
            this.Controls.Add(this.grtCart);
            this.Controls.Add(this.panel_nav_bar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "POSForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "POS";
            this.Load += new System.EventHandler(this.POSForm_Load);
            this.panel_nav_bar.ResumeLayout(false);
            this.panel_nav_bar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.panel_AddProduct.ResumeLayout(false);
            this.panel_AddProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grtCart)).EndInit();
            this.panelOperation.ResumeLayout(false);
            this.panel_SlideBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private Guna.UI2.WinForms.Guna2Panel panel_nav_bar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_nav_bar;
        private Guna.UI2.WinForms.Guna2Button btn_MinNav;
        private Guna.UI2.WinForms.Guna2Button btn_exit_nav;
        private Guna.UI2.WinForms.Guna2NumericUpDown numQuantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProductQuantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblProduct;
        private Guna.UI2.WinForms.Guna2Panel panel_AddProduct;
        private Guna.UI2.WinForms.Guna2Button btnPrintInvoice;
        private Guna.UI2.WinForms.Guna2DataGridView grtCart;
        private System.Windows.Forms.ComboBox cmbProducts;
        private Guna.UI2.WinForms.Guna2Panel panelOperation;
        private Guna.UI2.WinForms.Guna2Button btnDelete;
        private Guna.UI2.WinForms.Guna2Button btnEdit;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Guna.UI2.WinForms.Guna2Panel panel_SlideBar;
        private Guna.UI2.WinForms.Guna2Button btnProdducts;
        private Guna.UI2.WinForms.Guna2Button btnAbout;
        private Guna.UI2.WinForms.Guna2Button btnMain;
        private Guna.UI2.WinForms.Guna2Button btnPOS;
        private Guna.UI2.WinForms.Guna2Button btnReport;
        private Guna.UI2.WinForms.Guna2Button btnCategories;
        private Guna.UI2.WinForms.Guna2Button btnMenu;
        private Guna.UI2.WinForms.Guna2BorderlessForm BordarFormPOS;
        private System.Windows.Forms.ToolTip toolTip;
        private Guna.UI2.WinForms.Guna2DragControl DragControlPOS;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCutomerName;
        private Guna.UI2.WinForms.Guna2TextBox txtCustomerName;
    }
}
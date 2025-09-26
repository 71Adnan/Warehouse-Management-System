namespace Warehouse_Management_System
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.panel_NavBar = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_NavBar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_MinNavBar = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ExitNavBar = new Guna.UI2.WinForms.Guna2Button();
            this.panel_Main = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lbl_Login = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btnLogin = new Guna.UI2.WinForms.Guna2Button();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.pic_Main = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lbl_Main = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.DragControlMain = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.BorderFromMain = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.panelSideBar = new Guna.UI2.WinForms.Guna2Panel();
            this.btn_ProductManag = new Guna.UI2.WinForms.Guna2Button();
            this.btn_About = new Guna.UI2.WinForms.Guna2Button();
            this.btn_POS = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Report = new Guna.UI2.WinForms.Guna2Button();
            this.btn_ManageCategories = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Switch = new Guna.UI2.WinForms.Guna2Button();
            this.panel_NavBar.SuspendLayout();
            this.panel_Main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main)).BeginInit();
            this.panelSideBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_NavBar
            // 
            this.panel_NavBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_NavBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_NavBar.Controls.Add(this.lbl_NavBar);
            this.panel_NavBar.Controls.Add(this.btn_MinNavBar);
            this.panel_NavBar.Controls.Add(this.btn_ExitNavBar);
            this.panel_NavBar.Location = new System.Drawing.Point(0, 0);
            this.panel_NavBar.Name = "panel_NavBar";
            this.panel_NavBar.Size = new System.Drawing.Size(1280, 40);
            this.panel_NavBar.TabIndex = 5;
            // 
            // lbl_NavBar
            // 
            this.lbl_NavBar.BackColor = System.Drawing.Color.Transparent;
            this.lbl_NavBar.Enabled = false;
            this.lbl_NavBar.Font = new System.Drawing.Font("Winky Sans", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NavBar.Location = new System.Drawing.Point(12, 3);
            this.lbl_NavBar.Name = "lbl_NavBar";
            this.lbl_NavBar.Size = new System.Drawing.Size(48, 34);
            this.lbl_NavBar.TabIndex = 3;
            this.lbl_NavBar.Text = "Main";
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
            this.btn_MinNavBar.TabIndex = 1;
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
            this.btn_ExitNavBar.TabIndex = 1;
            this.btn_ExitNavBar.UseTransparentBackground = true;
            this.btn_ExitNavBar.Click += new System.EventHandler(this.btn_ExitNavBar_Click);
            // 
            // panel_Main
            // 
            this.panel_Main.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panel_Main.BackColor = System.Drawing.Color.Transparent;
            this.panel_Main.BorderColor = System.Drawing.Color.Black;
            this.panel_Main.BorderRadius = 30;
            this.panel_Main.Controls.Add(this.guna2PictureBox2);
            this.panel_Main.Controls.Add(this.guna2PictureBox1);
            this.panel_Main.Controls.Add(this.lbl_Login);
            this.panel_Main.Controls.Add(this.btnLogin);
            this.panel_Main.Controls.Add(this.txtPassword);
            this.panel_Main.Controls.Add(this.txtUsername);
            this.panel_Main.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_Main.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_Main.FillColor3 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_Main.FillColor4 = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_Main.Location = new System.Drawing.Point(479, 180);
            this.panel_Main.Name = "panel_Main";
            this.panel_Main.ShadowDecoration.BorderRadius = 30;
            this.panel_Main.ShadowDecoration.Depth = 5;
            this.panel_Main.ShadowDecoration.Enabled = true;
            this.panel_Main.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.panel_Main.Size = new System.Drawing.Size(370, 450);
            this.panel_Main.TabIndex = 4;
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(17, 220);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(40, 40);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox2.TabIndex = 4;
            this.guna2PictureBox2.TabStop = false;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(17, 128);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(40, 40);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 4;
            this.guna2PictureBox1.TabStop = false;
            // 
            // lbl_Login
            // 
            this.lbl_Login.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Login.Enabled = false;
            this.lbl_Login.Font = new System.Drawing.Font("Winky Sans SemiBold", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Login.Location = new System.Drawing.Point(118, 23);
            this.lbl_Login.Name = "lbl_Login";
            this.lbl_Login.Size = new System.Drawing.Size(123, 74);
            this.lbl_Login.TabIndex = 2;
            this.lbl_Login.Text = "LOGIN";
            this.lbl_Login.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnLogin
            // 
            this.btnLogin.BorderRadius = 10;
            this.btnLogin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLogin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLogin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLogin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btnLogin.Font = new System.Drawing.Font("Winky Sans Medium", 15.75F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(98, 323);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(180, 45);
            this.btnLogin.TabIndex = 1;
            this.btnLogin.TabStop = false;
            this.btnLogin.Text = "LOGIN";
            this.toolTip.SetToolTip(this.btnLogin, "Login");
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // txtPassword
            // 
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Location = new System.Drawing.Point(63, 225);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(6);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.PlaceholderText = "Password";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(260, 35);
            this.txtPassword.TabIndex = 2;
            this.toolTip.SetToolTip(this.txtPassword, "Password");
            // 
            // txtUsername
            // 
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUsername.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUsername.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtUsername.ForeColor = System.Drawing.Color.Black;
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUsername.Location = new System.Drawing.Point(63, 133);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(6);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Username";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(260, 35);
            this.txtUsername.TabIndex = 1;
            this.toolTip.SetToolTip(this.txtUsername, "Username");
            // 
            // pic_Main
            // 
            this.pic_Main.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pic_Main.BackColor = System.Drawing.Color.Transparent;
            this.pic_Main.Enabled = false;
            this.pic_Main.Image = ((System.Drawing.Image)(resources.GetObject("pic_Main.Image")));
            this.pic_Main.ImageRotate = 0F;
            this.pic_Main.Location = new System.Drawing.Point(343, 84);
            this.pic_Main.Name = "pic_Main";
            this.pic_Main.Size = new System.Drawing.Size(60, 60);
            this.pic_Main.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic_Main.TabIndex = 7;
            this.pic_Main.TabStop = false;
            // 
            // lbl_Main
            // 
            this.lbl_Main.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbl_Main.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Main.Enabled = false;
            this.lbl_Main.Font = new System.Drawing.Font("Winky Sans", 27.84906F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Main.Location = new System.Drawing.Point(414, 100);
            this.lbl_Main.Name = "lbl_Main";
            this.lbl_Main.Size = new System.Drawing.Size(511, 57);
            this.lbl_Main.TabIndex = 6;
            this.lbl_Main.Text = "Warehouse Management System";
            // 
            // DragControlMain
            // 
            this.DragControlMain.DockIndicatorTransparencyValue = 0.6D;
            this.DragControlMain.TargetControl = this.panel_NavBar;
            this.DragControlMain.TransparentWhileDrag = false;
            // 
            // BorderFromMain
            // 
            this.BorderFromMain.AnimateWindow = true;
            this.BorderFromMain.BorderRadius = 20;
            this.BorderFromMain.ContainerControl = this;
            this.BorderFromMain.DockIndicatorColor = System.Drawing.Color.Black;
            this.BorderFromMain.DockIndicatorTransparencyValue = 0.5D;
            this.BorderFromMain.DragForm = false;
            this.BorderFromMain.ResizeForm = false;
            this.BorderFromMain.TransparentWhileDrag = true;
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(175)))), ((int)(((byte)(185)))));
            this.panelSideBar.Controls.Add(this.btn_ProductManag);
            this.panelSideBar.Controls.Add(this.btn_About);
            this.panelSideBar.Controls.Add(this.btn_POS);
            this.panelSideBar.Controls.Add(this.btn_Report);
            this.panelSideBar.Controls.Add(this.btn_ManageCategories);
            this.panelSideBar.Location = new System.Drawing.Point(0, 40);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(165, 680);
            this.panelSideBar.TabIndex = 13;
            // 
            // btn_ProductManag
            // 
            this.btn_ProductManag.BackColor = System.Drawing.Color.Transparent;
            this.btn_ProductManag.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ProductManag.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ProductManag.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ProductManag.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ProductManag.FillColor = System.Drawing.Color.Transparent;
            this.btn_ProductManag.Font = new System.Drawing.Font("Comic Sans MS", 12.22642F, System.Drawing.FontStyle.Bold);
            this.btn_ProductManag.ForeColor = System.Drawing.Color.Black;
            this.btn_ProductManag.Image = ((System.Drawing.Image)(resources.GetObject("btn_ProductManag.Image")));
            this.btn_ProductManag.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_ProductManag.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_ProductManag.Location = new System.Drawing.Point(0, 225);
            this.btn_ProductManag.Name = "btn_ProductManag";
            this.btn_ProductManag.Size = new System.Drawing.Size(165, 65);
            this.btn_ProductManag.TabIndex = 12;
            this.btn_ProductManag.TabStop = false;
            this.btn_ProductManag.Text = "   Product";
            this.btn_ProductManag.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_ProductManag.Click += new System.EventHandler(this.btn_ProductManag_Click);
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
            // btn_Switch
            // 
            this.btn_Switch.BorderRadius = 10;
            this.btn_Switch.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Switch.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Switch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Switch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Switch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_Switch.Font = new System.Drawing.Font("Winky Sans Medium", 15.75F, System.Drawing.FontStyle.Bold);
            this.btn_Switch.ForeColor = System.Drawing.Color.White;
            this.btn_Switch.Image = ((System.Drawing.Image)(resources.GetObject("btn_Switch.Image")));
            this.btn_Switch.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_Switch.ImageOffset = new System.Drawing.Point(15, 0);
            this.btn_Switch.ImageSize = new System.Drawing.Size(37, 37);
            this.btn_Switch.Location = new System.Drawing.Point(563, 655);
            this.btn_Switch.Name = "btn_Switch";
            this.btn_Switch.Size = new System.Drawing.Size(206, 45);
            this.btn_Switch.TabIndex = 1;
            this.btn_Switch.TabStop = false;
            this.btn_Switch.Text = "  Switch User";
            this.btn_Switch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_Switch.Click += new System.EventHandler(this.btn_Switch_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnablePreventFocusChange;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.panelSideBar);
            this.Controls.Add(this.panel_NavBar);
            this.Controls.Add(this.panel_Main);
            this.Controls.Add(this.btn_Switch);
            this.Controls.Add(this.pic_Main);
            this.Controls.Add(this.lbl_Main);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmMain_KeyDown);
            this.panel_NavBar.ResumeLayout(false);
            this.panel_NavBar.PerformLayout();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_Main)).EndInit();
            this.panelSideBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panel_NavBar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_NavBar;
        private Guna.UI2.WinForms.Guna2Button btn_MinNavBar;
        private Guna.UI2.WinForms.Guna2Button btn_ExitNavBar;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel panel_Main;
        private Guna.UI2.WinForms.Guna2PictureBox pic_Main;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Main;
        private Guna.UI2.WinForms.Guna2DragControl DragControlMain;
        private Guna.UI2.WinForms.Guna2BorderlessForm BorderFromMain;
        private System.Windows.Forms.ToolTip toolTip;
        private Guna.UI2.WinForms.Guna2Panel panelSideBar;
        private Guna.UI2.WinForms.Guna2Button btn_ProductManag;
        private Guna.UI2.WinForms.Guna2Button btn_About;
        private Guna.UI2.WinForms.Guna2Button btn_POS;
        private Guna.UI2.WinForms.Guna2Button btn_Report;
        private Guna.UI2.WinForms.Guna2Button btn_ManageCategories;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_Login;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btn_Switch;
    }
}


namespace Warehouse_Management_System
{
    partial class frmCategoriesManag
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCategoriesManag));
            this.panel_nav_bar = new Guna.UI2.WinForms.Guna2Panel();
            this.lbl_NavBar = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.btn_ExitNav = new Guna.UI2.WinForms.Guna2Button();
            this.txt_CategoryName = new Guna.UI2.WinForms.Guna2TextBox();
            this.btn_Delete = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Edit = new Guna.UI2.WinForms.Guna2Button();
            this.btn_Add = new Guna.UI2.WinForms.Guna2Button();
            this.ls_Categories = new System.Windows.Forms.ListBox();
            this.BorderFormCategory = new Guna.UI2.WinForms.Guna2BorderlessForm(this.components);
            this.DragControlCategory = new Guna.UI2.WinForms.Guna2DragControl(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panel_Operations = new Guna.UI2.WinForms.Guna2Panel();
            this.panel_nav_bar.SuspendLayout();
            this.panel_Operations.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_nav_bar
            // 
            this.panel_nav_bar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_nav_bar.Controls.Add(this.lbl_NavBar);
            this.panel_nav_bar.Controls.Add(this.btn_ExitNav);
            this.panel_nav_bar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_nav_bar.Location = new System.Drawing.Point(0, 0);
            this.panel_nav_bar.Name = "panel_nav_bar";
            this.panel_nav_bar.Size = new System.Drawing.Size(1024, 40);
            this.panel_nav_bar.TabIndex = 14;
            // 
            // lbl_NavBar
            // 
            this.lbl_NavBar.BackColor = System.Drawing.Color.Transparent;
            this.lbl_NavBar.Enabled = false;
            this.lbl_NavBar.Font = new System.Drawing.Font("Winky Sans", 16.30189F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_NavBar.Location = new System.Drawing.Point(12, 3);
            this.lbl_NavBar.Name = "lbl_NavBar";
            this.lbl_NavBar.Size = new System.Drawing.Size(228, 34);
            this.lbl_NavBar.TabIndex = 3;
            this.lbl_NavBar.Text = "Categories Management";
            // 
            // btn_ExitNav
            // 
            this.btn_ExitNav.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_ExitNav.BackColor = System.Drawing.Color.Transparent;
            this.btn_ExitNav.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_ExitNav.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_ExitNav.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_ExitNav.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_ExitNav.FillColor = System.Drawing.Color.Empty;
            this.btn_ExitNav.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_ExitNav.ForeColor = System.Drawing.Color.White;
            this.btn_ExitNav.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(57)))), ((int)(((byte)(57)))));
            this.btn_ExitNav.Image = ((System.Drawing.Image)(resources.GetObject("btn_ExitNav.Image")));
            this.btn_ExitNav.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_ExitNav.Location = new System.Drawing.Point(976, 0);
            this.btn_ExitNav.Name = "btn_ExitNav";
            this.btn_ExitNav.Size = new System.Drawing.Size(50, 40);
            this.btn_ExitNav.TabIndex = 1;
            this.btn_ExitNav.UseTransparentBackground = true;
            this.btn_ExitNav.Click += new System.EventHandler(this.btn_ExitNav_Click);
            // 
            // txt_CategoryName
            // 
            this.txt_CategoryName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.txt_CategoryName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txt_CategoryName.DefaultText = "";
            this.txt_CategoryName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txt_CategoryName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txt_CategoryName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_CategoryName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txt_CategoryName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_CategoryName.Font = new System.Drawing.Font("Consolas", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_CategoryName.ForeColor = System.Drawing.Color.Black;
            this.txt_CategoryName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txt_CategoryName.Location = new System.Drawing.Point(64, 63);
            this.txt_CategoryName.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.txt_CategoryName.Name = "txt_CategoryName";
            this.txt_CategoryName.PlaceholderText = "";
            this.txt_CategoryName.SelectedText = "";
            this.txt_CategoryName.ShadowDecoration.BorderRadius = 15;
            this.txt_CategoryName.ShadowDecoration.Depth = 6;
            this.txt_CategoryName.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.txt_CategoryName.Size = new System.Drawing.Size(641, 46);
            this.txt_CategoryName.TabIndex = 13;
            this.txt_CategoryName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.Transparent;
            this.btn_Delete.BorderRadius = 10;
            this.btn_Delete.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Delete.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Delete.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Delete.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Delete.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_Delete.Font = new System.Drawing.Font("Winky Sans", 14.26415F, System.Drawing.FontStyle.Bold);
            this.btn_Delete.ForeColor = System.Drawing.Color.White;
            this.btn_Delete.Location = new System.Drawing.Point(42, 222);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.ShadowDecoration.BorderRadius = 20;
            this.btn_Delete.ShadowDecoration.Depth = 10;
            this.btn_Delete.ShadowDecoration.Enabled = true;
            this.btn_Delete.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_Delete.Size = new System.Drawing.Size(180, 45);
            this.btn_Delete.TabIndex = 10;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.Transparent;
            this.btn_Edit.BorderRadius = 10;
            this.btn_Edit.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Edit.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Edit.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Edit.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Edit.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_Edit.Font = new System.Drawing.Font("Winky Sans", 14.26415F, System.Drawing.FontStyle.Bold);
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(42, 139);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.ShadowDecoration.BorderRadius = 20;
            this.btn_Edit.ShadowDecoration.Depth = 10;
            this.btn_Edit.ShadowDecoration.Enabled = true;
            this.btn_Edit.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_Edit.Size = new System.Drawing.Size(180, 45);
            this.btn_Edit.TabIndex = 11;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.Color.Transparent;
            this.btn_Add.BorderRadius = 10;
            this.btn_Add.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_Add.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_Add.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_Add.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_Add.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(58)))), ((int)(((byte)(63)))));
            this.btn_Add.Font = new System.Drawing.Font("Winky Sans", 14.26415F, System.Drawing.FontStyle.Bold);
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(42, 56);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.ShadowDecoration.BorderRadius = 20;
            this.btn_Add.ShadowDecoration.Depth = 10;
            this.btn_Add.ShadowDecoration.Enabled = true;
            this.btn_Add.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.btn_Add.Size = new System.Drawing.Size(180, 45);
            this.btn_Add.TabIndex = 12;
            this.btn_Add.Text = "Add";
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // ls_Categories
            // 
            this.ls_Categories.BackColor = System.Drawing.Color.Gainsboro;
            this.ls_Categories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ls_Categories.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ls_Categories.FormattingEnabled = true;
            this.ls_Categories.ItemHeight = 28;
            this.ls_Categories.Location = new System.Drawing.Point(64, 118);
            this.ls_Categories.Name = "ls_Categories";
            this.ls_Categories.Size = new System.Drawing.Size(641, 560);
            this.ls_Categories.TabIndex = 9;
            this.ls_Categories.SelectedIndexChanged += new System.EventHandler(this.ls_Categories_SelectedIndexChanged);
            // 
            // BorderFormCategory
            // 
            this.BorderFormCategory.AnimateWindow = true;
            this.BorderFormCategory.AnimationInterval = 100;
            this.BorderFormCategory.BorderRadius = 20;
            this.BorderFormCategory.ContainerControl = this;
            this.BorderFormCategory.DockIndicatorColor = System.Drawing.Color.Black;
            this.BorderFormCategory.DockIndicatorTransparencyValue = 0.5D;
            this.BorderFormCategory.DragForm = false;
            this.BorderFormCategory.ResizeForm = false;
            this.BorderFormCategory.TransparentWhileDrag = true;
            // 
            // DragControlCategory
            // 
            this.DragControlCategory.DockIndicatorTransparencyValue = 0.6D;
            this.DragControlCategory.TargetControl = this.panel_nav_bar;
            this.DragControlCategory.TransparentWhileDrag = false;
            // 
            // panel_Operations
            // 
            this.panel_Operations.BackColor = System.Drawing.Color.Transparent;
            this.panel_Operations.BorderRadius = 30;
            this.panel_Operations.Controls.Add(this.btn_Delete);
            this.panel_Operations.Controls.Add(this.btn_Add);
            this.panel_Operations.Controls.Add(this.btn_Edit);
            this.panel_Operations.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(171)))), ((int)(((byte)(184)))));
            this.panel_Operations.Location = new System.Drawing.Point(744, 240);
            this.panel_Operations.Name = "panel_Operations";
            this.panel_Operations.ShadowDecoration.BorderRadius = 30;
            this.panel_Operations.ShadowDecoration.Depth = 5;
            this.panel_Operations.ShadowDecoration.Enabled = true;
            this.panel_Operations.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(10);
            this.panel_Operations.Size = new System.Drawing.Size(257, 334);
            this.panel_Operations.TabIndex = 15;
            // 
            // frmCategoriesManag
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.panel_Operations);
            this.Controls.Add(this.panel_nav_bar);
            this.Controls.Add(this.txt_CategoryName);
            this.Controls.Add(this.ls_Categories);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "frmCategoriesManag";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Categories";
            this.Load += new System.EventHandler(this.frmCategoriesManag_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCategoriesManag_KeyDown);
            this.panel_nav_bar.ResumeLayout(false);
            this.panel_nav_bar.PerformLayout();
            this.panel_Operations.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel panel_nav_bar;
        private Guna.UI2.WinForms.Guna2HtmlLabel lbl_NavBar;
        private Guna.UI2.WinForms.Guna2TextBox txt_CategoryName;
        private Guna.UI2.WinForms.Guna2Button btn_Delete;
        private Guna.UI2.WinForms.Guna2Button btn_Edit;
        private Guna.UI2.WinForms.Guna2Button btn_Add;
        private System.Windows.Forms.ListBox ls_Categories;
        private Guna.UI2.WinForms.Guna2Button btn_ExitNav;
        private Guna.UI2.WinForms.Guna2BorderlessForm BorderFormCategory;
        private Guna.UI2.WinForms.Guna2DragControl DragControlCategory;
        private System.Windows.Forms.ToolTip toolTip1;
        private Guna.UI2.WinForms.Guna2Panel panel_Operations;
    }
}
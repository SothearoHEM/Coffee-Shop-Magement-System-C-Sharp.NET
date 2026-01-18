namespace Coffee_shop
{
    partial class CashierMainForm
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
            panel3 = new Panel();
            logout_bt = new Button();
            customer_bt = new Button();
            cashier_bt = new Button();
            addProduct_bt = new Button();
            dashboard_bt = new Button();
            login_namelabel = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            close = new Label();
            label6 = new Label();
            adminAddProduct1 = new AdminAddProduct();
            cashierCustomerForm1 = new cashierCustomerForm();
            cashierForm1 = new cashierForm();
            adminDashboard1 = new AdminDashboard();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Highlight;
            panel3.Controls.Add(logout_bt);
            panel3.Controls.Add(customer_bt);
            panel3.Controls.Add(cashier_bt);
            panel3.Controls.Add(addProduct_bt);
            panel3.Controls.Add(dashboard_bt);
            panel3.Controls.Add(login_namelabel);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(pictureBox1);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 55);
            panel3.Name = "panel3";
            panel3.Size = new Size(255, 732);
            panel3.TabIndex = 3;
            // 
            // logout_bt
            // 
            logout_bt.BackColor = SystemColors.Highlight;
            logout_bt.FlatStyle = FlatStyle.Flat;
            logout_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            logout_bt.ForeColor = SystemColors.ButtonFace;
            logout_bt.Location = new Point(12, 657);
            logout_bt.Name = "logout_bt";
            logout_bt.Size = new Size(227, 45);
            logout_bt.TabIndex = 29;
            logout_bt.Text = "LOGOUT";
            logout_bt.UseVisualStyleBackColor = false;
            logout_bt.Click += logout_bt_Click;
            // 
            // customer_bt
            // 
            customer_bt.BackColor = SystemColors.Highlight;
            customer_bt.FlatStyle = FlatStyle.Flat;
            customer_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            customer_bt.ForeColor = SystemColors.ButtonFace;
            customer_bt.Location = new Point(12, 455);
            customer_bt.Name = "customer_bt";
            customer_bt.Size = new Size(227, 45);
            customer_bt.TabIndex = 28;
            customer_bt.Text = "Customer";
            customer_bt.UseVisualStyleBackColor = false;
            customer_bt.Click += customer_bt_Click;
            // 
            // cashier_bt
            // 
            cashier_bt.BackColor = SystemColors.Highlight;
            cashier_bt.FlatStyle = FlatStyle.Flat;
            cashier_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_bt.ForeColor = SystemColors.ButtonFace;
            cashier_bt.Location = new Point(12, 385);
            cashier_bt.Name = "cashier_bt";
            cashier_bt.Size = new Size(227, 45);
            cashier_bt.TabIndex = 27;
            cashier_bt.Text = "Cashier";
            cashier_bt.UseVisualStyleBackColor = false;
            cashier_bt.Click += cashier_bt_Click;
            // 
            // addProduct_bt
            // 
            addProduct_bt.BackColor = SystemColors.Highlight;
            addProduct_bt.FlatStyle = FlatStyle.Flat;
            addProduct_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addProduct_bt.ForeColor = SystemColors.ButtonFace;
            addProduct_bt.Location = new Point(12, 318);
            addProduct_bt.Name = "addProduct_bt";
            addProduct_bt.Size = new Size(227, 45);
            addProduct_bt.TabIndex = 26;
            addProduct_bt.Text = "Add Product";
            addProduct_bt.UseVisualStyleBackColor = false;
            addProduct_bt.Click += addProduct_bt_Click;
            // 
            // dashboard_bt
            // 
            dashboard_bt.BackColor = SystemColors.Highlight;
            dashboard_bt.FlatStyle = FlatStyle.Flat;
            dashboard_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dashboard_bt.ForeColor = SystemColors.ButtonFace;
            dashboard_bt.Location = new Point(12, 247);
            dashboard_bt.Name = "dashboard_bt";
            dashboard_bt.Size = new Size(227, 45);
            dashboard_bt.TabIndex = 25;
            dashboard_bt.Text = "Dachboard";
            dashboard_bt.UseVisualStyleBackColor = false;
            dashboard_bt.Click += dashboard_bt_Click;
            // 
            // login_namelabel
            // 
            login_namelabel.AutoSize = true;
            login_namelabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_namelabel.ForeColor = SystemColors.ButtonHighlight;
            login_namelabel.Location = new Point(38, 188);
            login_namelabel.Name = "login_namelabel";
            login_namelabel.Size = new Size(153, 25);
            login_namelabel.TabIndex = 24;
            login_namelabel.Text = "Username: Admin";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Highlight;
            label1.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(38, 147);
            label1.Name = "label1";
            label1.Size = new Size(177, 41);
            label1.TabIndex = 12;
            label1.Text = "Cashier's Portal";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = Properties.Resources.dac6d9cb_cd8d_466b_ac3e_32cce33df899_removebg_preview;
            pictureBox1.Location = new Point(52, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(close);
            panel1.Controls.Add(label6);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1570, 55);
            panel1.TabIndex = 2;
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(1484, 9);
            close.Name = "close";
            close.Size = new Size(32, 41);
            close.TabIndex = 22;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ButtonFace;
            label6.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(12, 9);
            label6.Name = "label6";
            label6.Size = new Size(363, 41);
            label6.TabIndex = 11;
            label6.Text = "Coffee Shop Management System";
            // 
            // adminAddProduct1
            // 
            adminAddProduct1.Location = new Point(261, 61);
            adminAddProduct1.Name = "adminAddProduct1";
            adminAddProduct1.Size = new Size(1297, 714);
            adminAddProduct1.TabIndex = 4;
            // 
            // cashierCustomerForm1
            // 
            cashierCustomerForm1.Location = new Point(261, 61);
            cashierCustomerForm1.Name = "cashierCustomerForm1";
            cashierCustomerForm1.Size = new Size(1297, 714);
            cashierCustomerForm1.TabIndex = 23;
            // 
            // cashierForm1
            // 
            cashierForm1.Location = new Point(261, 61);
            cashierForm1.Name = "cashierForm1";
            cashierForm1.Size = new Size(1297, 714);
            cashierForm1.TabIndex = 23;
            // 
            // adminDashboard1
            // 
            adminDashboard1.Location = new Point(261, 61);
            adminDashboard1.Name = "adminDashboard1";
            adminDashboard1.Size = new Size(1297, 714);
            adminDashboard1.TabIndex = 23;
            // 
            // CashierMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1570, 787);
            Controls.Add(adminDashboard1);
            Controls.Add(cashierForm1);
            Controls.Add(cashierCustomerForm1);
            Controls.Add(adminAddProduct1);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CashierMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CashierMainForm";
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel3;
        private Button logout_bt;
        private Button customer_bt;
        private Button cashier_bt;
        private Button addProduct_bt;
        private Button dashboard_bt;
        private Label login_namelabel;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Label close;
        private Label label6;
        private AdminAddProduct adminAddProduct1;
        private cashierCustomerForm cashierCustomerForm1;
        private cashierForm cashierForm1;
        private AdminDashboard adminDashboard1;
    }
}
namespace Coffee_shop
{
    partial class AdminMainForm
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
            panel1 = new Panel();
            close = new Label();
            label6 = new Label();
            panel3 = new Panel();
            logout_bt = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            register = new Button();
            login_namelabel = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            adminAdduser1 = new AdminAdduser();
            adminAddProduct1 = new AdminAddProduct();
            cashierCustomerForm1 = new cashierCustomerForm();
            adminDashboard1 = new AdminDashboard();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            panel1.TabIndex = 0;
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
            // panel3
            // 
            panel3.BackColor = SystemColors.Highlight;
            panel3.Controls.Add(logout_bt);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(register);
            panel3.Controls.Add(login_namelabel);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(pictureBox1);
            panel3.Dock = DockStyle.Left;
            panel3.Location = new Point(0, 55);
            panel3.Name = "panel3";
            panel3.Size = new Size(255, 732);
            panel3.TabIndex = 1;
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
            // button3
            // 
            button3.BackColor = SystemColors.Highlight;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ButtonFace;
            button3.Location = new Point(12, 455);
            button3.Name = "button3";
            button3.Size = new Size(227, 45);
            button3.TabIndex = 28;
            button3.Text = "Customer";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.Highlight;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(12, 385);
            button2.Name = "button2";
            button2.Size = new Size(227, 45);
            button2.TabIndex = 27;
            button2.Text = "Add Product";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.Highlight;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(12, 318);
            button1.Name = "button1";
            button1.Size = new Size(227, 45);
            button1.TabIndex = 26;
            button1.Text = "Add Cashier";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // register
            // 
            register.BackColor = SystemColors.Highlight;
            register.FlatStyle = FlatStyle.Flat;
            register.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register.ForeColor = SystemColors.ButtonFace;
            register.Location = new Point(12, 247);
            register.Name = "register";
            register.Size = new Size(227, 45);
            register.TabIndex = 25;
            register.Text = "Dachboard";
            register.UseVisualStyleBackColor = false;
            register.Click += register_Click;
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
            label1.Size = new Size(169, 41);
            label1.TabIndex = 12;
            label1.Text = "Admin's Portal";
            label1.Click += label1_Click;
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
            // adminAdduser1
            // 
            adminAdduser1.Location = new Point(261, 61);
            adminAdduser1.Name = "adminAdduser1";
            adminAdduser1.Size = new Size(1297, 714);
            adminAdduser1.TabIndex = 2;
            // 
            // adminAddProduct1
            // 
            adminAddProduct1.Location = new Point(261, 63);
            adminAddProduct1.Name = "adminAddProduct1";
            adminAddProduct1.Size = new Size(1300, 712);
            adminAddProduct1.TabIndex = 23;
            // 
            // cashierCustomerForm1
            // 
            cashierCustomerForm1.Location = new Point(261, 61);
            cashierCustomerForm1.Name = "cashierCustomerForm1";
            cashierCustomerForm1.Size = new Size(1297, 714);
            cashierCustomerForm1.TabIndex = 23;
            // 
            // adminDashboard1
            // 
            adminDashboard1.Location = new Point(261, 63);
            adminDashboard1.Name = "adminDashboard1";
            adminDashboard1.Size = new Size(1300, 712);
            adminDashboard1.TabIndex = 23;
            // 
            // AdminMainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1570, 787);
            Controls.Add(adminDashboard1);
            Controls.Add(cashierCustomerForm1);
            Controls.Add(adminAddProduct1);
            Controls.Add(adminAdduser1);
            Controls.Add(panel3);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminMainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminMainForm";
            Load += AdminMainForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private PictureBox pictureBox1;
        private Label label6;
        private Label label1;
        private Label login_namelabel;
        private Button logout_bt;
        private Button button3;
        private Button button2;
        private Button button1;
        private Button register;
        private Label close;
        private AdminAdduser adminAdduser1;
        private AdminAddProduct adminAddProduct1;
        private cashierCustomerForm cashierCustomerForm1;
        private AdminDashboard adminDashboard1;
    }
}
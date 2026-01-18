namespace Coffee_shop
{
    partial class SigninForm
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
            label6 = new Label();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            register = new Button();
            login_bt = new Button();
            login_showpass = new CheckBox();
            login_pass = new TextBox();
            login_name = new TextBox();
            label4 = new Label();
            login_namelabel = new Label();
            label2 = new Label();
            close = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.HotTrack;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(register);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(310, 450);
            panel1.TabIndex = 20;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(12, 165);
            label6.Name = "label6";
            label6.Size = new Size(294, 33);
            label6.TabIndex = 9;
            label6.Text = "Coffee Shop Management System";
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = Properties.Resources.dac6d9cb_cd8d_466b_ac3e_32cce33df899_removebg_preview;
            pictureBox1.Location = new Point(90, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(139, 114);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(90, 368);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 9;
            label5.Text = "Create new account";
            label5.Click += label5_Click;
            // 
            // register
            // 
            register.BackColor = SystemColors.Highlight;
            register.FlatStyle = FlatStyle.Flat;
            register.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register.ForeColor = SystemColors.ButtonFace;
            register.Location = new Point(41, 391);
            register.Name = "register";
            register.Size = new Size(240, 36);
            register.TabIndex = 9;
            register.Text = "Register";
            register.UseVisualStyleBackColor = false;
            register.Click += register_signin_Click;
            // 
            // login_bt
            // 
            login_bt.BackColor = SystemColors.Highlight;
            login_bt.FlatStyle = FlatStyle.Flat;
            login_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_bt.ForeColor = SystemColors.ButtonFace;
            login_bt.Location = new Point(396, 360);
            login_bt.Name = "login_bt";
            login_bt.Size = new Size(140, 36);
            login_bt.TabIndex = 28;
            login_bt.Text = "LOG IN";
            login_bt.UseVisualStyleBackColor = false;
            login_bt.Click += login_bt_Click;
            // 
            // login_showpass
            // 
            login_showpass.AutoSize = true;
            login_showpass.Location = new Point(325, 247);
            login_showpass.Name = "login_showpass";
            login_showpass.Size = new Size(132, 24);
            login_showpass.TabIndex = 27;
            login_showpass.Text = "Show Password";
            login_showpass.UseVisualStyleBackColor = true;
            login_showpass.CheckedChanged += login_showpass_CheckedChanged;
            // 
            // login_pass
            // 
            login_pass.Location = new Point(325, 214);
            login_pass.Name = "login_pass";
            login_pass.PasswordChar = '*';
            login_pass.Size = new Size(260, 27);
            login_pass.TabIndex = 26;
            // 
            // login_name
            // 
            login_name.Location = new Point(324, 147);
            login_name.Name = "login_name";
            login_name.Size = new Size(260, 27);
            login_name.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(325, 186);
            label4.Name = "label4";
            label4.Size = new Size(91, 25);
            label4.TabIndex = 24;
            label4.Text = "Password:";
            label4.Click += label4_Click;
            // 
            // login_namelabel
            // 
            login_namelabel.AutoSize = true;
            login_namelabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_namelabel.Location = new Point(325, 119);
            login_namelabel.Name = "login_namelabel";
            login_namelabel.Size = new Size(95, 25);
            login_namelabel.TabIndex = 23;
            login_namelabel.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(324, 48);
            label2.Name = "label2";
            label2.Size = new Size(98, 41);
            label2.TabIndex = 22;
            label2.Text = "SIGN IN";
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(580, 9);
            close.Name = "close";
            close.Size = new Size(32, 41);
            close.TabIndex = 21;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // SigninForm
            // 
            AcceptButton = login_bt;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 450);
            Controls.Add(panel1);
            Controls.Add(login_bt);
            Controls.Add(login_showpass);
            Controls.Add(login_pass);
            Controls.Add(login_name);
            Controls.Add(label4);
            Controls.Add(login_namelabel);
            Controls.Add(label2);
            Controls.Add(close);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SigninForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SigninForm";
            Load += SigninForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label6;
        private PictureBox pictureBox1;
        private Label label5;
        private Button register;
        private Button login_bt;
        private CheckBox login_showpass;
        private TextBox login_pass;
        private TextBox login_name;
        private Label label4;
        private Label login_namelabel;
        private Label label2;
        private Label close;
    }
}
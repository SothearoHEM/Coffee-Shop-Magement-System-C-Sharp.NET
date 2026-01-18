namespace Coffee_shop
{
    partial class RegisterForm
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
            register_signin = new Button();
            register_bt = new Button();
            register_showpass = new CheckBox();
            register_pass = new TextBox();
            register_name = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            close = new Label();
            register_com_pass = new TextBox();
            label7 = new Label();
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
            panel1.Controls.Add(register_signin);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(310, 450);
            panel1.TabIndex = 9;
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
            pictureBox1.Location = new Point(88, 48);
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
            label5.Location = new Point(78, 368);
            label5.Name = "label5";
            label5.Size = new Size(178, 20);
            label5.TabIndex = 9;
            label5.Text = "Already have an account?";
            // 
            // register_signin
            // 
            register_signin.BackColor = SystemColors.Highlight;
            register_signin.FlatStyle = FlatStyle.Flat;
            register_signin.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_signin.ForeColor = SystemColors.ButtonFace;
            register_signin.Location = new Point(38, 391);
            register_signin.Name = "register_signin";
            register_signin.Size = new Size(240, 36);
            register_signin.TabIndex = 9;
            register_signin.Text = "SIGN IN";
            register_signin.UseVisualStyleBackColor = false;
            register_signin.Click += register_signin_Click;
            // 
            // register_bt
            // 
            register_bt.BackColor = SystemColors.Highlight;
            register_bt.FlatStyle = FlatStyle.Flat;
            register_bt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_bt.ForeColor = SystemColors.ButtonFace;
            register_bt.Location = new Point(392, 368);
            register_bt.Name = "register_bt";
            register_bt.Size = new Size(140, 36);
            register_bt.TabIndex = 17;
            register_bt.Text = "SIGN UP";
            register_bt.UseVisualStyleBackColor = false;
            register_bt.Click += register_bt_Click;
            // 
            // register_showpass
            // 
            register_showpass.AutoSize = true;
            register_showpass.Location = new Point(327, 296);
            register_showpass.Name = "register_showpass";
            register_showpass.Size = new Size(132, 24);
            register_showpass.TabIndex = 16;
            register_showpass.Text = "Show Password";
            register_showpass.UseVisualStyleBackColor = true;
            register_showpass.CheckedChanged += register_showpass_CheckedChanged;
            // 
            // register_pass
            // 
            register_pass.Location = new Point(327, 205);
            register_pass.Name = "register_pass";
            register_pass.PasswordChar = '*';
            register_pass.Size = new Size(260, 27);
            register_pass.TabIndex = 15;
            // 
            // register_name
            // 
            register_name.Location = new Point(327, 147);
            register_name.Name = "register_name";
            register_name.Size = new Size(260, 27);
            register_name.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(327, 177);
            label4.Name = "label4";
            label4.Size = new Size(91, 25);
            label4.TabIndex = 13;
            label4.Text = "Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(328, 119);
            label3.Name = "label3";
            label3.Size = new Size(95, 25);
            label3.TabIndex = 12;
            label3.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(327, 48);
            label2.Name = "label2";
            label2.Size = new Size(102, 41);
            label2.TabIndex = 11;
            label2.Text = "Register";
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(583, 9);
            close.Name = "close";
            close.Size = new Size(32, 41);
            close.TabIndex = 10;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // register_com_pass
            // 
            register_com_pass.Location = new Point(327, 263);
            register_com_pass.Name = "register_com_pass";
            register_com_pass.PasswordChar = '*';
            register_com_pass.Size = new Size(260, 27);
            register_com_pass.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(327, 235);
            label7.Name = "label7";
            label7.Size = new Size(166, 25);
            label7.TabIndex = 18;
            label7.Text = "Comfirm Password:";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 450);
            Controls.Add(register_com_pass);
            Controls.Add(label7);
            Controls.Add(panel1);
            Controls.Add(register_bt);
            Controls.Add(register_showpass);
            Controls.Add(register_pass);
            Controls.Add(register_name);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(close);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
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
        private Button register_signin;
        private Button register_bt;
        private CheckBox register_showpass;
        private TextBox register_pass;
        private TextBox register_name;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label close;
        private TextBox register_com_pass;
        private Label label7;
    }
}
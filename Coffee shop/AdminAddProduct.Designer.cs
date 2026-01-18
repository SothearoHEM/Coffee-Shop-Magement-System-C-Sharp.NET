namespace Coffee_shop
{
    partial class AdminAddProduct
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label6 = new Label();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            product_status = new ComboBox();
            product_type = new ComboBox();
            product_image_Import = new Button();
            panel3 = new Panel();
            product_pictureView = new PictureBox();
            adminAdduser_clearBt = new Button();
            adminAdduser_deleteBt = new Button();
            adminAdduser_updateBt = new Button();
            adminAddProduct_addBt = new Button();
            label5 = new Label();
            product_price = new TextBox();
            label4 = new Label();
            product_stock = new TextBox();
            label3 = new Label();
            label2 = new Label();
            product_name = new TextBox();
            label1 = new Label();
            product_id = new TextBox();
            login_namelabel = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)product_pictureView).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label6);
            panel1.Controls.Add(dataGridView1);
            panel1.Location = new Point(16, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(1266, 378);
            panel1.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ButtonHighlight;
            label6.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(3, 7);
            label6.Name = "label6";
            label6.Size = new Size(189, 41);
            label6.TabIndex = 15;
            label6.Text = "Data of Products";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.AppWorkspace;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(3, 51);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1260, 324);
            dataGridView1.TabIndex = 14;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(product_status);
            panel2.Controls.Add(product_type);
            panel2.Controls.Add(product_image_Import);
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(adminAdduser_clearBt);
            panel2.Controls.Add(adminAdduser_deleteBt);
            panel2.Controls.Add(adminAdduser_updateBt);
            panel2.Controls.Add(adminAddProduct_addBt);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(product_price);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(product_stock);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(product_name);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(product_id);
            panel2.Controls.Add(login_namelabel);
            panel2.Location = new Point(16, 408);
            panel2.Name = "panel2";
            panel2.Size = new Size(1266, 296);
            panel2.TabIndex = 1;
            // 
            // product_status
            // 
            product_status.FormattingEnabled = true;
            product_status.Items.AddRange(new object[] { "Available", "Unavailable" });
            product_status.Location = new Point(525, 120);
            product_status.Name = "product_status";
            product_status.Size = new Size(260, 28);
            product_status.TabIndex = 46;
            // 
            // product_type
            // 
            product_type.FormattingEnabled = true;
            product_type.Items.AddRange(new object[] { "Meal", "Drinks" });
            product_type.Location = new Point(141, 119);
            product_type.Name = "product_type";
            product_type.Size = new Size(260, 28);
            product_type.TabIndex = 45;
            // 
            // product_image_Import
            // 
            product_image_Import.BackColor = SystemColors.Highlight;
            product_image_Import.FlatStyle = FlatStyle.Flat;
            product_image_Import.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            product_image_Import.ForeColor = SystemColors.ButtonFace;
            product_image_Import.Location = new Point(1078, 163);
            product_image_Import.Name = "product_image_Import";
            product_image_Import.Size = new Size(140, 45);
            product_image_Import.TabIndex = 44;
            product_image_Import.Text = "Import";
            product_image_Import.UseVisualStyleBackColor = false;
            product_image_Import.Click += product_image_Import_Click;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveBorder;
            panel3.Controls.Add(product_pictureView);
            panel3.Location = new Point(1078, 22);
            panel3.Name = "panel3";
            panel3.Size = new Size(140, 125);
            panel3.TabIndex = 39;
            // 
            // product_pictureView
            // 
            product_pictureView.Location = new Point(0, 0);
            product_pictureView.Name = "product_pictureView";
            product_pictureView.Size = new Size(140, 125);
            product_pictureView.SizeMode = PictureBoxSizeMode.StretchImage;
            product_pictureView.TabIndex = 0;
            product_pictureView.TabStop = false;
            // 
            // adminAdduser_clearBt
            // 
            adminAdduser_clearBt.BackColor = SystemColors.Highlight;
            adminAdduser_clearBt.FlatStyle = FlatStyle.Flat;
            adminAdduser_clearBt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adminAdduser_clearBt.ForeColor = SystemColors.ButtonFace;
            adminAdduser_clearBt.Location = new Point(776, 202);
            adminAdduser_clearBt.Name = "adminAdduser_clearBt";
            adminAdduser_clearBt.Size = new Size(227, 45);
            adminAdduser_clearBt.TabIndex = 43;
            adminAdduser_clearBt.Text = "Clear";
            adminAdduser_clearBt.UseVisualStyleBackColor = false;
            adminAdduser_clearBt.Click += adminAdduser_clearBt_Click;
            // 
            // adminAdduser_deleteBt
            // 
            adminAdduser_deleteBt.BackColor = SystemColors.Highlight;
            adminAdduser_deleteBt.FlatStyle = FlatStyle.Flat;
            adminAdduser_deleteBt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adminAdduser_deleteBt.ForeColor = SystemColors.ButtonFace;
            adminAdduser_deleteBt.Location = new Point(525, 202);
            adminAdduser_deleteBt.Name = "adminAdduser_deleteBt";
            adminAdduser_deleteBt.Size = new Size(227, 45);
            adminAdduser_deleteBt.TabIndex = 42;
            adminAdduser_deleteBt.Text = "Delete";
            adminAdduser_deleteBt.UseVisualStyleBackColor = false;
            adminAdduser_deleteBt.Click += adminAdduser_deleteBt_Click;
            // 
            // adminAdduser_updateBt
            // 
            adminAdduser_updateBt.BackColor = SystemColors.Highlight;
            adminAdduser_updateBt.FlatStyle = FlatStyle.Flat;
            adminAdduser_updateBt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adminAdduser_updateBt.ForeColor = SystemColors.ButtonFace;
            adminAdduser_updateBt.Location = new Point(275, 202);
            adminAdduser_updateBt.Name = "adminAdduser_updateBt";
            adminAdduser_updateBt.Size = new Size(227, 45);
            adminAdduser_updateBt.TabIndex = 41;
            adminAdduser_updateBt.Text = "Update";
            adminAdduser_updateBt.UseVisualStyleBackColor = false;
            adminAdduser_updateBt.Click += adminAdduser_updateBt_Click;
            // 
            // adminAddProduct_addBt
            // 
            adminAddProduct_addBt.BackColor = SystemColors.Highlight;
            adminAddProduct_addBt.FlatStyle = FlatStyle.Flat;
            adminAddProduct_addBt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            adminAddProduct_addBt.ForeColor = SystemColors.ButtonFace;
            adminAddProduct_addBt.Location = new Point(25, 202);
            adminAddProduct_addBt.Name = "adminAddProduct_addBt";
            adminAddProduct_addBt.Size = new Size(227, 45);
            adminAddProduct_addBt.TabIndex = 40;
            adminAddProduct_addBt.Text = "Add";
            adminAddProduct_addBt.UseVisualStyleBackColor = false;
            adminAddProduct_addBt.Click += adminAdduser_addBt_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(424, 122);
            label5.Name = "label5";
            label5.Size = new Size(64, 25);
            label5.TabIndex = 38;
            label5.Text = "Status:";
            // 
            // product_price
            // 
            product_price.Location = new Point(525, 65);
            product_price.Name = "product_price";
            product_price.Size = new Size(260, 27);
            product_price.TabIndex = 37;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(424, 67);
            label4.Name = "label4";
            label4.Size = new Size(73, 25);
            label4.TabIndex = 36;
            label4.Text = "Price($):";
            // 
            // product_stock
            // 
            product_stock.Location = new Point(525, 14);
            product_stock.Name = "product_stock";
            product_stock.Size = new Size(260, 27);
            product_stock.TabIndex = 35;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(424, 16);
            label3.Name = "label3";
            label3.Size = new Size(59, 25);
            label3.TabIndex = 34;
            label3.Text = "Stock:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 120);
            label2.Name = "label2";
            label2.Size = new Size(53, 25);
            label2.TabIndex = 32;
            label2.Text = "Type:";
            // 
            // product_name
            // 
            product_name.Location = new Point(141, 64);
            product_name.Name = "product_name";
            product_name.Size = new Size(260, 27);
            product_name.TabIndex = 31;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 64);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 30;
            label1.Text = "Product Name:";
            // 
            // product_id
            // 
            product_id.Location = new Point(141, 11);
            product_id.Name = "product_id";
            product_id.Size = new Size(260, 27);
            product_id.TabIndex = 29;
            // 
            // login_namelabel
            // 
            login_namelabel.AutoSize = true;
            login_namelabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_namelabel.Location = new Point(15, 13);
            login_namelabel.Name = "login_namelabel";
            login_namelabel.Size = new Size(101, 25);
            login_namelabel.TabIndex = 28;
            login_namelabel.Text = "Product ID:";
            login_namelabel.Click += login_namelabel_Click;
            // 
            // AdminAddProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "AdminAddProduct";
            Size = new Size(1302, 721);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)product_pictureView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private DataGridView dataGridView1;
        private Label label6;
        private Label label5;
        private TextBox product_price;
        private Label label4;
        private TextBox product_stock;
        private Label label3;
        private Label label2;
        private TextBox product_name;
        private Label label1;
        private TextBox product_id;
        private Label login_namelabel;
        private Button adminAdduser_clearBt;
        private Button adminAdduser_deleteBt;
        private Button adminAdduser_updateBt;
        private Button adminAddProduct_addBt;
        private Button product_image_Import;
        private Panel panel3;
        private PictureBox product_pictureView;
        private ComboBox product_status;
        private ComboBox product_type;
    }
}

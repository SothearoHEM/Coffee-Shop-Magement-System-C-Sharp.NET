namespace Coffee_shop
{
    partial class cashierForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(cashierForm));
            panel1 = new Panel();
            display_change = new Label();
            display_total_price = new Label();
            cashier_receiptbt = new Button();
            cashier_paybt = new Button();
            label9 = new Label();
            cashier_amount = new TextBox();
            label8 = new Label();
            lcashier_productPrice1 = new Label();
            orderTable = new DataGridView();
            panel2 = new Panel();
            menuTable = new DataGridView();
            label6 = new Label();
            panel3 = new Panel();
            cashier_qty = new NumericUpDown();
            label3 = new Label();
            label1 = new Label();
            cashier_productID = new ComboBox();
            cashier_clearbt = new Button();
            cashier_removebt = new Button();
            cashier_addbt = new Button();
            label5 = new Label();
            label4 = new Label();
            cashier_productName = new Label();
            cashier_productPrice = new Label();
            cashier_type = new ComboBox();
            label2 = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)orderTable).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)menuTable).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)cashier_qty).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(display_change);
            panel1.Controls.Add(display_total_price);
            panel1.Controls.Add(cashier_receiptbt);
            panel1.Controls.Add(cashier_paybt);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(cashier_amount);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(lcashier_productPrice1);
            panel1.Controls.Add(orderTable);
            panel1.Location = new Point(835, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(447, 695);
            panel1.TabIndex = 0;
            // 
            // display_change
            // 
            display_change.AutoSize = true;
            display_change.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            display_change.Location = new Point(184, 509);
            display_change.Name = "display_change";
            display_change.Size = new Size(72, 25);
            display_change.TabIndex = 63;
            display_change.Text = "Change";
            // 
            // display_total_price
            // 
            display_total_price.AutoSize = true;
            display_total_price.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            display_total_price.Location = new Point(184, 397);
            display_total_price.Name = "display_total_price";
            display_total_price.Size = new Size(91, 25);
            display_total_price.TabIndex = 62;
            display_total_price.Text = "Total Price";
            // 
            // cashier_receiptbt
            // 
            cashier_receiptbt.BackColor = SystemColors.Highlight;
            cashier_receiptbt.FlatStyle = FlatStyle.Flat;
            cashier_receiptbt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_receiptbt.ForeColor = SystemColors.ButtonFace;
            cashier_receiptbt.Location = new Point(116, 616);
            cashier_receiptbt.Name = "cashier_receiptbt";
            cashier_receiptbt.Size = new Size(227, 45);
            cashier_receiptbt.TabIndex = 61;
            cashier_receiptbt.Text = "Receipt";
            cashier_receiptbt.UseVisualStyleBackColor = false;
            cashier_receiptbt.Click += cashier_receiptbt_Click;
            // 
            // cashier_paybt
            // 
            cashier_paybt.BackColor = SystemColors.Highlight;
            cashier_paybt.FlatStyle = FlatStyle.Flat;
            cashier_paybt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_paybt.ForeColor = SystemColors.ButtonFace;
            cashier_paybt.Location = new Point(116, 550);
            cashier_paybt.Name = "cashier_paybt";
            cashier_paybt.Size = new Size(227, 45);
            cashier_paybt.TabIndex = 60;
            cashier_paybt.Text = "Pay";
            cashier_paybt.UseVisualStyleBackColor = false;
            cashier_paybt.Click += cashier_paybt_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.Location = new Point(83, 509);
            label9.Name = "label9";
            label9.Size = new Size(96, 25);
            label9.TabIndex = 56;
            label9.Text = "Change($):";
            // 
            // cashier_amount
            // 
            cashier_amount.Location = new Point(184, 453);
            cashier_amount.Name = "cashier_amount";
            cashier_amount.Size = new Size(159, 27);
            cashier_amount.TabIndex = 36;
            cashier_amount.KeyDown += cashier_amount_KeyDown;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Location = new Point(83, 454);
            label8.Name = "label8";
            label8.Size = new Size(101, 25);
            label8.TabIndex = 55;
            label8.Text = "Amount($):";
            // 
            // lcashier_productPrice1
            // 
            lcashier_productPrice1.AutoSize = true;
            lcashier_productPrice1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lcashier_productPrice1.Location = new Point(83, 397);
            lcashier_productPrice1.Name = "lcashier_productPrice1";
            lcashier_productPrice1.Size = new Size(73, 25);
            lcashier_productPrice1.TabIndex = 54;
            lcashier_productPrice1.Text = "Price($):";
            // 
            // orderTable
            // 
            orderTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            orderTable.BackgroundColor = SystemColors.AppWorkspace;
            orderTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            orderTable.Location = new Point(13, 13);
            orderTable.Name = "orderTable";
            orderTable.RowHeadersWidth = 51;
            orderTable.Size = new Size(415, 333);
            orderTable.TabIndex = 18;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.Controls.Add(menuTable);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(13, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(816, 349);
            panel2.TabIndex = 1;
            // 
            // menuTable
            // 
            menuTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            menuTable.BackgroundColor = SystemColors.AppWorkspace;
            menuTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            menuTable.Location = new Point(17, 56);
            menuTable.Name = "menuTable";
            menuTable.RowHeadersWidth = 51;
            menuTable.Size = new Size(786, 281);
            menuTable.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ButtonHighlight;
            label6.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(17, 12);
            label6.Name = "label6";
            label6.Size = new Size(75, 41);
            label6.TabIndex = 16;
            label6.Text = "Menu";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ButtonHighlight;
            panel3.Controls.Add(cashier_qty);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label1);
            panel3.Controls.Add(cashier_productID);
            panel3.Controls.Add(cashier_clearbt);
            panel3.Controls.Add(cashier_removebt);
            panel3.Controls.Add(cashier_addbt);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(cashier_productName);
            panel3.Controls.Add(cashier_productPrice);
            panel3.Controls.Add(cashier_type);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(13, 367);
            panel3.Name = "panel3";
            panel3.Size = new Size(816, 340);
            panel3.TabIndex = 2;
            // 
            // cashier_qty
            // 
            cashier_qty.Location = new Point(531, 101);
            cashier_qty.Name = "cashier_qty";
            cashier_qty.Size = new Size(260, 27);
            cashier_qty.TabIndex = 63;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(94, 154);
            label3.Name = "label3";
            label3.Size = new Size(53, 25);
            label3.TabIndex = 62;
            label3.Text = "Price:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(17, 104);
            label1.Name = "label1";
            label1.Size = new Size(130, 25);
            label1.TabIndex = 61;
            label1.Text = "Product Name:";
            // 
            // cashier_productID
            // 
            cashier_productID.FormattingEnabled = true;
            cashier_productID.Location = new Point(531, 43);
            cashier_productID.Name = "cashier_productID";
            cashier_productID.Size = new Size(260, 28);
            cashier_productID.TabIndex = 60;
            cashier_productID.SelectedIndexChanged += cashier_productID_SelectedIndexChanged;
            // 
            // cashier_clearbt
            // 
            cashier_clearbt.BackColor = SystemColors.Highlight;
            cashier_clearbt.FlatStyle = FlatStyle.Flat;
            cashier_clearbt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_clearbt.ForeColor = SystemColors.ButtonFace;
            cashier_clearbt.Location = new Point(558, 252);
            cashier_clearbt.Name = "cashier_clearbt";
            cashier_clearbt.Size = new Size(227, 45);
            cashier_clearbt.TabIndex = 59;
            cashier_clearbt.Text = "Clear";
            cashier_clearbt.UseVisualStyleBackColor = false;
            cashier_clearbt.Click += cashier_clearbt_Click;
            // 
            // cashier_removebt
            // 
            cashier_removebt.BackColor = SystemColors.Highlight;
            cashier_removebt.FlatStyle = FlatStyle.Flat;
            cashier_removebt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_removebt.ForeColor = SystemColors.ButtonFace;
            cashier_removebt.Location = new Point(289, 252);
            cashier_removebt.Name = "cashier_removebt";
            cashier_removebt.Size = new Size(227, 45);
            cashier_removebt.TabIndex = 58;
            cashier_removebt.Text = "Remove";
            cashier_removebt.UseVisualStyleBackColor = false;
            cashier_removebt.Click += cashier_removebt_Click;
            // 
            // cashier_addbt
            // 
            cashier_addbt.BackColor = SystemColors.Highlight;
            cashier_addbt.FlatStyle = FlatStyle.Flat;
            cashier_addbt.Font = new Font("iKampuchea001_O'Chrov", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_addbt.ForeColor = SystemColors.ButtonFace;
            cashier_addbt.Location = new Point(17, 252);
            cashier_addbt.Name = "cashier_addbt";
            cashier_addbt.Size = new Size(227, 45);
            cashier_addbt.TabIndex = 57;
            cashier_addbt.Text = "Add";
            cashier_addbt.UseVisualStyleBackColor = false;
            cashier_addbt.Click += cashier_addbt_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(477, 101);
            label5.Name = "label5";
            label5.Size = new Size(48, 25);
            label5.TabIndex = 52;
            label5.Text = "QTY:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(424, 49);
            label4.Name = "label4";
            label4.Size = new Size(101, 25);
            label4.TabIndex = 51;
            label4.Text = "Product ID:";
            // 
            // cashier_productName
            // 
            cashier_productName.AutoSize = true;
            cashier_productName.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_productName.Location = new Point(153, 104);
            cashier_productName.Name = "cashier_productName";
            cashier_productName.Size = new Size(126, 25);
            cashier_productName.TabIndex = 50;
            cashier_productName.Text = "Product Name";
            cashier_productName.Click += cashier_productName_Click;
            // 
            // cashier_productPrice
            // 
            cashier_productPrice.AutoSize = true;
            cashier_productPrice.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cashier_productPrice.Location = new Point(153, 154);
            cashier_productPrice.Name = "cashier_productPrice";
            cashier_productPrice.Size = new Size(49, 25);
            cashier_productPrice.TabIndex = 49;
            cashier_productPrice.Text = "Price";
            // 
            // cashier_type
            // 
            cashier_type.FormattingEnabled = true;
            cashier_type.Items.AddRange(new object[] { "Meal", "Drinks" });
            cashier_type.Location = new Point(153, 43);
            cashier_type.Name = "cashier_type";
            cashier_type.Size = new Size(260, 28);
            cashier_type.TabIndex = 48;
            cashier_type.SelectedIndexChanged += cashier_type_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(94, 42);
            label2.Name = "label2";
            label2.Size = new Size(53, 25);
            label2.TabIndex = 47;
            label2.Text = "Type:";
            // 
            // printDocument1
            // 
            printDocument1.BeginPrint += printDocument1_BeginPrint;
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // cashierForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "cashierForm";
            Size = new Size(1302, 721);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)orderTable).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)menuTable).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)cashier_qty).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Label label6;
        private DataGridView orderTable;
        private DataGridView menuTable;
        private Label label5;
        private Label label4;
        private Label cashier_productName;
        private Label cashier_productPrice;
        private ComboBox cashier_type;
        private Label label2;
        private Label label8;
        private Label lcashier_productPrice1;
        private Label label9;
        private TextBox cashier_amount;
        private Button cashier_receiptbt;
        private Button cashier_paybt;
        private Button cashier_clearbt;
        private Button cashier_removebt;
        private Button cashier_addbt;
        private ComboBox cashier_productID;
        private Label label1;
        private Label label3;
        private NumericUpDown cashier_qty;
        private Label display_change;
        private Label display_total_price;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
    }
}

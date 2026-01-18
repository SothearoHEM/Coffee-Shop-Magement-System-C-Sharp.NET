namespace Coffee_shop
{
    partial class cashierCustomerForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            panel2 = new Panel();
            CustomerTable = new DataGridView();
            label6 = new Label();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CustomerTable).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ButtonHighlight;
            panel2.Controls.Add(CustomerTable);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(17, 20);
            panel2.Name = "panel2";
            panel2.Size = new Size(1266, 684);
            panel2.TabIndex = 2;
            // 
            // CustomerTable
            // 
            CustomerTable.AllowUserToAddRows = false;
            CustomerTable.AllowUserToDeleteRows = false;
            CustomerTable.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            CustomerTable.BackgroundColor = SystemColors.AppWorkspace;
            CustomerTable.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Info;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            CustomerTable.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            CustomerTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CustomerTable.Location = new Point(17, 56);
            CustomerTable.Name = "CustomerTable";
            CustomerTable.RowHeadersWidth = 51;
            CustomerTable.Size = new Size(1232, 611);
            CustomerTable.TabIndex = 17;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ButtonHighlight;
            label6.Font = new Font("iKampuchea001_O'Chrov", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(17, 12);
            label6.Name = "label6";
            label6.Size = new Size(160, 41);
            label6.TabIndex = 16;
            label6.Text = "All Customers";
            // 
            // cashierCustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel2);
            Name = "cashierCustomerForm";
            Size = new Size(1302, 721);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)CustomerTable).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel2;
        private DataGridView CustomerTable;
        private Label label6;
    }
}

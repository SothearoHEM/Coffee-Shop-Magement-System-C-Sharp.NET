using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coffee_shop
{
    public partial class CashierMainForm : Form
    {
        public CashierMainForm()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void logout_bt_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                this.Hide();
                SigninForm login = new SigninForm();
                login.Show();
            }
        }

        private void dashboard_bt_Click(object sender, EventArgs e)
        {
            adminDashboard1.Visible = true;
            cashierCustomerForm1.Visible = false;
            cashierForm1.Visible = false;
            adminAddProduct1.Visible = false;
            AdminDashboard adminDashboard = adminDashboard1 as AdminDashboard;
            if(adminDashboard != null)
            {
                adminDashboard.refreshData();
            }
        }

        private void addProduct_bt_Click(object sender, EventArgs e)
        {
            adminAddProduct1.Visible = true;
            adminDashboard1.Visible = false;

            cashierCustomerForm1.Visible = false;
            cashierForm1.Visible = false;
            AdminAddProduct adminAddProduct = adminAddProduct1 as AdminAddProduct;
            if (adminAddProduct != null)
            {
                adminAddProduct.refreshData();
            }
        }

        private void cashier_bt_Click(object sender, EventArgs e)
        {
            cashierForm1.Visible = true;
            adminDashboard1.Visible = false;
            cashierCustomerForm1.Visible = false;
            adminAddProduct1.Visible = false;
            cashierForm cashierForm = cashierForm1 as cashierForm;
            if (cashierForm != null)
            {
                cashierForm.refreshData();
            }
        }

        private void customer_bt_Click(object sender, EventArgs e)
        {
            cashierCustomerForm1.Visible = true;    
            cashierForm1.Visible = false;
            adminDashboard1.Visible = false;
            adminAddProduct1.Visible = false;
            cashierCustomerForm cashierCustomerForm = cashierCustomerForm1 as cashierCustomerForm;
            if (cashierCustomerForm != null)
            {
                cashierCustomerForm.refreshData();
            }
        }
    }
}

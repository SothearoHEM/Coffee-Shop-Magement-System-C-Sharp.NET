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
    public partial class AdminMainForm : Form
    {
        public AdminMainForm()
        {
            InitializeComponent();
        }

        private void AdminMainForm_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {
            DialogResult dialog = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void adminAdduser1_Load(object sender, EventArgs e)
        {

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

        private void register_Click(object sender, EventArgs e)
        {
            adminDashboard1.Visible = true;
            adminAdduser1.Visible = false;
            adminAddProduct1.Visible = false;
            cashierCustomerForm1.Visible = false;
            AdminDashboard adminDashboard = adminDashboard1 as AdminDashboard;
            if (adminDashboard != null)
            {
                adminDashboard.refreshData();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            adminDashboard1.Visible = false;
            adminAdduser1.Visible = true;
            adminAddProduct1.Visible = false;
            cashierCustomerForm1.Visible = false;
            AdminAdduser adminAdduser = adminAdduser1 as AdminAdduser;
            if (adminAdduser != null)
            {
                adminAdduser.refreshData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            adminDashboard1.Visible = false;
            adminAdduser1.Visible = false;
            adminAddProduct1.Visible = true;
            cashierCustomerForm1.Visible = false;
            AdminAddProduct adminAddProduct = adminAddProduct1 as AdminAddProduct;
            if (adminAddProduct != null)
            {
                adminAddProduct.refreshData();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            adminDashboard1.Visible = false;
            adminAdduser1.Visible = false;
            adminAddProduct1.Visible = false;
            cashierCustomerForm1.Visible = true;
            cashierCustomerForm cashierCustomerForm = cashierCustomerForm1 as cashierCustomerForm;
            if (cashierCustomerForm != null)
            {
                cashierCustomerForm.refreshData();
            }
        }
    }
}

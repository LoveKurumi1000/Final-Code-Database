using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASM_1
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            Products pForm = new Products();
            pForm.ShowDialog(); // Chạy xong quay về menu
        }

        private void btnEmployees_Click(object sender, EventArgs e)
        {
            Emlooyees form = new Emlooyees();
            form.ShowDialog();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            Customers form = new Customers();
            form.ShowDialog();
        }

        private void btnSalesInvoices_Click(object sender, EventArgs e)
        {
            SalesInvoices form = new SalesInvoices();
            form.ShowDialog();
        }

        private void btnSalesDetails_Click(object sender, EventArgs e)
        {
            SalesDetails form = new SalesDetails();
            form.ShowDialog();
        }

        private void btnProductImports_Click(object sender, EventArgs e)
        {
            ProductImports form = new ProductImports();
            form.ShowDialog();
        }

        private void btnUserAccounts_Click(object sender, EventArgs e)
        {
            cboEmployee form = new cboEmployee();
            form.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

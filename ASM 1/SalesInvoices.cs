using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASM_1
{
    public partial class SalesInvoices : Form
    {
        string connectionString = "Server=MSI\\SQLEXPRESS;Database=ASM_1;Trusted_Connection=True;";
        public SalesInvoices()
        {
            InitializeComponent();
        }

        private void SalesInvoices_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadCustomers();
            LoadInvoices();
        }

        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT EmployeeID, EmployeeName FROM tblEmployees";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbEmployees.DataSource = dt;
                cmbEmployees.DisplayMember = "EmployeeName";
                cmbEmployees.ValueMember = "EmployeeID";
            }
        }

        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT CustomerID, CustomerName FROM tblCustomers";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbCustomers.DataSource = dt;
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerID";
            }
        }

        private void LoadInvoices()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT si.InvoiceID, e.EmployeeName, c.CustomerName, si.InvoiceDate
                                 FROM tblSalesInvoices si
                                 JOIN tblEmployees e ON si.EmployeeID = e.EmployeeID
                                 JOIN tblCustomers c ON si.CustomerID = c.CustomerID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtInvoiceID.Text = row.Cells["InvoiceID"].Value.ToString();
                cmbEmployees.Text = row.Cells["EmployeeName"].Value.ToString();
                cmbCustomers.Text = row.Cells["CustomerName"].Value.ToString();
                dtpInvoiceDate.Value = Convert.ToDateTime(row.Cells["InvoiceDate"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO tblSalesInvoices (EmployeeID, CustomerID, InvoiceDate) VALUES (@EmpID, @CustID, @Date)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpID", cmbEmployees.SelectedValue);
                cmd.Parameters.AddWithValue("@CustID", cmbCustomers.SelectedValue);
                cmd.Parameters.AddWithValue("@Date", dtpInvoiceDate.Value);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadInvoices();
            MessageBox.Show("Invoice added successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                MessageBox.Show("Please select an invoice to update.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE tblSalesInvoices SET EmployeeID=@EmpID, CustomerID=@CustID, InvoiceDate=@Date WHERE InvoiceID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpID", cmbEmployees.SelectedValue);
                cmd.Parameters.AddWithValue("@CustID", cmbCustomers.SelectedValue);
                cmd.Parameters.AddWithValue("@Date", dtpInvoiceDate.Value);
                cmd.Parameters.AddWithValue("@ID", txtInvoiceID.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadInvoices();
            MessageBox.Show("Invoice updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtInvoiceID.Text))
            {
                MessageBox.Show("Please select an invoice to delete.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM tblSalesInvoices WHERE InvoiceID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", txtInvoiceID.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadInvoices();
            MessageBox.Show("Invoice deleted successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInvoiceID.Clear();
            cmbEmployees.SelectedIndex = -1;
            cmbCustomers.SelectedIndex = -1;
            dtpInvoiceDate.Value = DateTime.Now;
            MessageBox.Show("Form cleared!");
        }

    }
}

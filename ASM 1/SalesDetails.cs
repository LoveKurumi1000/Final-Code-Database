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
    public partial class SalesDetails : Form
    {
        string connectionString = "Server=MSI\\SQLEXPRESS;Database=ASM_1;Trusted_Connection=True;";
        public SalesDetails()
        {
            InitializeComponent();
        }
        private void SalesDetails_Load(object sender, EventArgs e)
        {
            LoadInvoices();
            LoadProducts();
            LoadSalesDetails();
        }

        // Load danh sách hóa đơn
        private void LoadInvoices()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT InvoiceID FROM tblSalesInvoices";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbInvoices.DataSource = dt;
                cmbInvoices.DisplayMember = "InvoiceID";
                cmbInvoices.ValueMember = "InvoiceID";
            }
        }

        // Load danh sách sản phẩm
        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductID, ProductName FROM tblProducts";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbProducts.DataSource = dt;
                cmbProducts.DisplayMember = "ProductName";
                cmbProducts.ValueMember = "ProductID";
            }
        }

        // Load chi tiết hóa đơn
        private void LoadSalesDetails()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT sd.SalesDetailID, sd.InvoiceID, p.ProductName, sd.Quantity, sd.UnitPrice
                                 FROM tblSalesDetails sd
                                 JOIN tblProducts p ON sd.ProductID = p.ProductID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // Click vào DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtSalesDetailID.Text = row.Cells["SalesDetailID"].Value.ToString();
                cmbInvoices.Text = row.Cells["InvoiceID"].Value.ToString();
                cmbProducts.Text = row.Cells["ProductName"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int invoiceId = (int)cmbInvoices.SelectedValue;
            int productId = (int)cmbProducts.SelectedValue;
            int quantity = int.Parse(txtQuantity.Text);
            decimal unitPrice = decimal.Parse(txtUnitPrice.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO tblSalesDetails (InvoiceID, ProductID, Quantity, UnitPrice) VALUES (@InvoiceID, @ProductID, @Quantity, @UnitPrice)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadSalesDetails();
            MessageBox.Show("Sales detail added successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtSalesDetailID.Text);
            int invoiceId = (int)cmbInvoices.SelectedValue;
            int productId = (int)cmbProducts.SelectedValue;
            int quantity = int.Parse(txtQuantity.Text);
            decimal unitPrice = decimal.Parse(txtUnitPrice.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE tblSalesDetails 
                                 SET InvoiceID=@InvoiceID, ProductID=@ProductID, Quantity=@Quantity, UnitPrice=@UnitPrice
                                 WHERE SalesDetailID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@UnitPrice", unitPrice);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadSalesDetails();
            MessageBox.Show("Sales detail updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtSalesDetailID.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM tblSalesDetails WHERE SalesDetailID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadSalesDetails();
            MessageBox.Show("Sales detail deleted successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSalesDetailID.Clear(); 
            cmbInvoices.SelectedIndex = -1; 
            cmbProducts.SelectedIndex = -1; 
            txtQuantity.Clear(); 
            txtUnitPrice.Clear();
            MessageBox.Show("Form cleared!");
        }
    }
}

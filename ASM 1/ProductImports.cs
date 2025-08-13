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
    public partial class ProductImports : Form
    {
        string connectionString = "Server=MSI\\SQLEXPRESS;Database=ASM_1;Trusted_Connection=True;";

        public ProductImports()
        {
            InitializeComponent();
        }
        private void ProductImports_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadImports();
        }

        // Load danh sách sản phẩm vào ComboBox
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

        // Load danh sách nhập hàng
        private void LoadImports()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT pi.ImportID, p.ProductName, pi.Quantity, pi.ImportDate
                                 FROM tblProductImports pi
                                 JOIN tblProducts p ON pi.ProductID = p.ProductID";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        // Khi click vào 1 dòng trong DataGridView
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtImportID.Text = row.Cells["ImportID"].Value.ToString();
                cmbProducts.Text = row.Cells["ProductName"].Value.ToString();
                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                dtpImportDate.Value = Convert.ToDateTime(row.Cells["ImportDate"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(cmbProducts.SelectedValue);
            int quantity = int.Parse(txtQuantity.Text);
            DateTime importDate = dtpImportDate.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO tblProductImports (ProductID, Quantity, ImportDate) VALUES (@ProductID, @Quantity, @ImportDate)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@ImportDate", importDate);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadImports();
            MessageBox.Show("Import record added successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int importId = int.Parse(txtImportID.Text);
            int productId = Convert.ToInt32(cmbProducts.SelectedValue);
            int quantity = int.Parse(txtQuantity.Text);
            DateTime importDate = dtpImportDate.Value;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE tblProductImports SET ProductID=@ProductID, Quantity=@Quantity, ImportDate=@ImportDate WHERE ImportID=@ImportID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@ImportDate", importDate);
                cmd.Parameters.AddWithValue("@ImportID", importId);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadImports();
            MessageBox.Show("Import record updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int importId = int.Parse(txtImportID.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM tblProductImports WHERE ImportID=@ImportID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ImportID", importId);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadImports();
            MessageBox.Show("Import record deleted successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtImportID.Clear();              
            cmbProducts.SelectedIndex = -1;  
            txtQuantity.Clear();             
            dtpImportDate.Value = DateTime.Now;
            MessageBox.Show("Form cleared!");
        }
    }
}

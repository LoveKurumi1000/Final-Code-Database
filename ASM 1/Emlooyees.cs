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
    public partial class Emlooyees : Form
    {
        string connectionString = "Server=MSI\\SQLEXPRESS;Database=ASM_1;Trusted_Connection=True;";
        public Emlooyees()
        {
            InitializeComponent();
        }

        private void Employees_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM tblEmployees";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvEmployees.DataSource = dt; // DataGridView tên dgvEmployees
            }
        }

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                txtEmployeeID.Text = row.Cells["EmployeeID"].Value.ToString();
                txtEmployeeName.Text = row.Cells["EmployeeName"].Value.ToString();
                txtRole.Text = row.Cells["Role"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtEmployeeName.Text;
            string role = txtRole.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO tblEmployees (EmployeeName, Role) VALUES (@Name, @Role)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Role", role);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadEmployees();
            MessageBox.Show("Employee added successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtEmployeeID.Text);
            string name = txtEmployeeName.Text;
            string role = txtRole.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE tblEmployees SET EmployeeName=@Name, Role=@Role WHERE EmployeeID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadEmployees();
            MessageBox.Show("Employee updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtEmployeeID.Text);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM tblEmployees WHERE EmployeeID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", id);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadEmployees();
            MessageBox.Show("Employee deleted successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtEmployeeID.Clear();
            txtEmployeeName.Clear();
            txtRole.Clear();
            MessageBox.Show("Form cleared!");
        }
    }
}

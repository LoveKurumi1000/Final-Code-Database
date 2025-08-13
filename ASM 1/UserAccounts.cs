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
    public partial class cboEmployee : Form
    {
        string connectionString = "Server=MSI\\SQLEXPRESS;Database=ASM_1;Trusted_Connection=True;";
        public cboEmployee()
        {
            InitializeComponent();
        }

        private void cboEmployee_Load(object sender, EventArgs e)
        {
            LoadEmployeesToCombo();
        }

        private void LoadEmployeesToCombo()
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
                cmbEmployees.SelectedIndex = -1;
            }
        }

        private void LoadUserAccounts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, EmployeeID, Username, PasswordHash FROM tblUserAccounts";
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
                txtUserID.Text = row.Cells["UserID"].Value.ToString();
                cmbEmployees.SelectedValue = row.Cells["EmployeeID"].Value;
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["PasswordHash"].Value.ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbEmployees.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO tblUserAccounts (EmployeeID, Username, PasswordHash) VALUES (@EmpID, @Username, @Password)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpID", cmbEmployees.SelectedValue);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadUserAccounts();
            MessageBox.Show("User account added successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                MessageBox.Show("Please select a record to update.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE tblUserAccounts SET EmployeeID=@EmpID, Username=@Username, PasswordHash=@Password WHERE UserID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@EmpID", cmbEmployees.SelectedValue);
                cmd.Parameters.AddWithValue("@Username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                cmd.Parameters.AddWithValue("@ID", txtUserID.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadUserAccounts();
            MessageBox.Show("User account updated successfully!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                MessageBox.Show("Please select a record to delete.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM tblUserAccounts WHERE UserID=@ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", txtUserID.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }

            LoadUserAccounts();
            MessageBox.Show("User account deleted successfully!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUserID.Clear();
            cmbEmployees.SelectedIndex = -1; // Clear selection
            txtUsername.Clear();
            txtPassword.Clear();
            MessageBox.Show("Form cleared!");
        }
    }
}

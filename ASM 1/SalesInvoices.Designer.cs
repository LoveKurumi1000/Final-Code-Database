namespace ASM_1
{
    partial class SalesInvoices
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmployee = new Label();
            cmbEmployees = new ComboBox();
            lblCustomer = new Label();
            cmbCustomers = new ComboBox();
            lblInvoiceDate = new Label();
            dtpInvoiceDate = new DateTimePicker();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dataGridView1 = new DataGridView();
            label1 = new Label();
            txtInvoiceID = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblEmployee
            // 
            lblEmployee.AutoSize = true;
            lblEmployee.Location = new Point(115, 90);
            lblEmployee.Name = "lblEmployee";
            lblEmployee.Size = new Size(90, 25);
            lblEmployee.TabIndex = 0;
            lblEmployee.Text = "Employee";
            // 
            // cmbEmployees
            // 
            cmbEmployees.FormattingEnabled = true;
            cmbEmployees.Location = new Point(244, 82);
            cmbEmployees.Name = "cmbEmployees";
            cmbEmployees.Size = new Size(365, 33);
            cmbEmployees.TabIndex = 1;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(115, 210);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(89, 25);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "Customer";
            // 
            // cmbCustomers
            // 
            cmbCustomers.FormattingEnabled = true;
            cmbCustomers.Location = new Point(244, 210);
            cmbCustomers.Name = "cmbCustomers";
            cmbCustomers.Size = new Size(365, 33);
            cmbCustomers.TabIndex = 3;
            // 
            // lblInvoiceDate
            // 
            lblInvoiceDate.AutoSize = true;
            lblInvoiceDate.Location = new Point(115, 323);
            lblInvoiceDate.Name = "lblInvoiceDate";
            lblInvoiceDate.Size = new Size(110, 25);
            lblInvoiceDate.TabIndex = 4;
            lblInvoiceDate.Text = "Invoice Date";
            // 
            // dtpInvoiceDate
            // 
            dtpInvoiceDate.Location = new Point(244, 323);
            dtpInvoiceDate.Name = "dtpInvoiceDate";
            dtpInvoiceDate.Size = new Size(300, 31);
            dtpInvoiceDate.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(115, 424);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(344, 424);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(600, 424);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(855, 424);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 9;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(115, 526);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(852, 225);
            dataGridView1.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(655, 90);
            label1.Name = "label1";
            label1.Size = new Size(86, 25);
            label1.TabIndex = 11;
            label1.Text = "InvoiceID";
            // 
            // txtInvoiceID
            // 
            txtInvoiceID.Location = new Point(760, 90);
            txtInvoiceID.Name = "txtInvoiceID";
            txtInvoiceID.Size = new Size(207, 31);
            txtInvoiceID.TabIndex = 12;
            // 
            // SalesInvoices
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1207, 869);
            Controls.Add(txtInvoiceID);
            Controls.Add(label1);
            Controls.Add(dataGridView1);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dtpInvoiceDate);
            Controls.Add(lblInvoiceDate);
            Controls.Add(cmbCustomers);
            Controls.Add(lblCustomer);
            Controls.Add(cmbEmployees);
            Controls.Add(lblEmployee);
            Name = "SalesInvoices";
            Text = "SalesInvoices";
            Load += SalesInvoices_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmployee;
        private ComboBox cmbEmployees;
        private Label lblCustomer;
        private ComboBox cmbCustomers;
        private Label lblInvoiceDate;
        private DateTimePicker dtpInvoiceDate;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dataGridView1;
        private Label label1;
        private TextBox txtInvoiceID;
    }
}
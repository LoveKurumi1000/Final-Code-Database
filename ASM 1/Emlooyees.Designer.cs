namespace ASM_1
{
    partial class Emlooyees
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
            label1 = new Label();
            txtEmployeeName = new TextBox();
            btnAdd = new Button();
            lblRole = new Label();
            txtRole = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvEmployees = new DataGridView();
            txtEmployeeID = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(226, 110);
            label1.Name = "label1";
            label1.Size = new Size(142, 25);
            label1.TabIndex = 0;
            label1.Text = "Employee Name";
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(389, 110);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.Size = new Size(360, 31);
            txtEmployeeName.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(226, 348);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Location = new Point(226, 220);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(46, 25);
            lblRole.TabIndex = 3;
            lblRole.Text = "Role";
            // 
            // txtRole
            // 
            txtRole.Location = new Point(389, 214);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(360, 31);
            txtRole.TabIndex = 4;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(557, 348);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(896, 348);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(1234, 348);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 7;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dgvEmployees
            // 
            dgvEmployees.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmployees.Location = new Point(224, 431);
            dgvEmployees.Name = "dgvEmployees";
            dgvEmployees.RowHeadersWidth = 62;
            dgvEmployees.Size = new Size(1122, 335);
            dgvEmployees.TabIndex = 8;
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(389, 31);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(360, 31);
            txtEmployeeID.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(226, 31);
            label2.Name = "label2";
            label2.Size = new Size(108, 25);
            label2.TabIndex = 10;
            label2.Text = "EmployeeID";
            // 
            // Emlooyees
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1458, 839);
            Controls.Add(label2);
            Controls.Add(txtEmployeeID);
            Controls.Add(dgvEmployees);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(txtRole);
            Controls.Add(lblRole);
            Controls.Add(btnAdd);
            Controls.Add(txtEmployeeName);
            Controls.Add(label1);
            Name = "Emlooyees";
            Text = "Emlooyees";
            ((System.ComponentModel.ISupportInitialize)dgvEmployees).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEmployeeName;
        private Button btnAdd;
        private Label lblRole;
        private TextBox txtRole;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvEmployees;
        private TextBox txtEmployeeID;
        private Label label2;
    }
}
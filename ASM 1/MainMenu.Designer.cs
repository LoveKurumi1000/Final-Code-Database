namespace ASM_1
{
    partial class MainMenu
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
            btnProducts = new Button();
            btnEmployees = new Button();
            btnUserAccounts = new Button();
            btnCustomers = new Button();
            btnSalesInvoices = new Button();
            btnSalesDetails = new Button();
            btnProductImports = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(118, 236);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(145, 34);
            btnProducts.TabIndex = 0;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnEmployees
            // 
            btnEmployees.Location = new Point(118, 372);
            btnEmployees.Name = "btnEmployees";
            btnEmployees.Size = new Size(145, 34);
            btnEmployees.TabIndex = 1;
            btnEmployees.Text = "Employees";
            btnEmployees.UseVisualStyleBackColor = true;
            btnEmployees.Click += btnEmployees_Click;
            // 
            // btnUserAccounts
            // 
            btnUserAccounts.Location = new Point(118, 510);
            btnUserAccounts.Name = "btnUserAccounts";
            btnUserAccounts.Size = new Size(145, 34);
            btnUserAccounts.TabIndex = 2;
            btnUserAccounts.Text = "UserAccounts";
            btnUserAccounts.UseVisualStyleBackColor = true;
            btnUserAccounts.Click += btnUserAccounts_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(474, 236);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(112, 34);
            btnCustomers.TabIndex = 3;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnSalesInvoices
            // 
            btnSalesInvoices.Location = new Point(474, 372);
            btnSalesInvoices.Name = "btnSalesInvoices";
            btnSalesInvoices.Size = new Size(112, 34);
            btnSalesInvoices.TabIndex = 4;
            btnSalesInvoices.Text = "SalesInvoices";
            btnSalesInvoices.UseVisualStyleBackColor = true;
            btnSalesInvoices.Click += btnSalesInvoices_Click;
            // 
            // btnSalesDetails
            // 
            btnSalesDetails.Location = new Point(474, 510);
            btnSalesDetails.Name = "btnSalesDetails";
            btnSalesDetails.Size = new Size(112, 34);
            btnSalesDetails.TabIndex = 5;
            btnSalesDetails.Text = "SalesDetails";
            btnSalesDetails.UseVisualStyleBackColor = true;
            btnSalesDetails.Click += btnSalesDetails_Click;
            // 
            // btnProductImports
            // 
            btnProductImports.Location = new Point(798, 236);
            btnProductImports.Name = "btnProductImports";
            btnProductImports.Size = new Size(144, 34);
            btnProductImports.TabIndex = 6;
            btnProductImports.Text = "ProductImports";
            btnProductImports.UseVisualStyleBackColor = true;
            btnProductImports.Click += btnProductImports_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(118, 641);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(824, 34);
            btnExit.TabIndex = 7;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 771);
            Controls.Add(btnExit);
            Controls.Add(btnProductImports);
            Controls.Add(btnSalesDetails);
            Controls.Add(btnSalesInvoices);
            Controls.Add(btnCustomers);
            Controls.Add(btnUserAccounts);
            Controls.Add(btnEmployees);
            Controls.Add(btnProducts);
            Name = "MainMenu";
            Text = "MainMenu";
            ResumeLayout(false);
        }

        #endregion

        private Button btnProducts;
        private Button btnEmployees;
        private Button btnUserAccounts;
        private Button btnCustomers;
        private Button btnSalesInvoices;
        private Button btnSalesDetails;
        private Button btnProductImports;
        private Button btnExit;
    }
}
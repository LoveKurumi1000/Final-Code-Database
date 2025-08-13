namespace ASM_1
{
    partial class SalesDetails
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
            lblInvoice = new Label();
            cmbInvoices = new ComboBox();
            lblProduct = new Label();
            cmbProducts = new ComboBox();
            lblQuantity = new Label();
            txtQuantity = new TextBox();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dataGridView1 = new DataGridView();
            txtSalesDetailID = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblInvoice
            // 
            lblInvoice.AutoSize = true;
            lblInvoice.Location = new Point(76, 64);
            lblInvoice.Name = "lblInvoice";
            lblInvoice.Size = new Size(68, 25);
            lblInvoice.TabIndex = 0;
            lblInvoice.Text = "Invoice";
            // 
            // cmbInvoices
            // 
            cmbInvoices.FormattingEnabled = true;
            cmbInvoices.Location = new Point(204, 61);
            cmbInvoices.Name = "cmbInvoices";
            cmbInvoices.Size = new Size(348, 33);
            cmbInvoices.TabIndex = 1;
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(76, 172);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(74, 25);
            lblProduct.TabIndex = 2;
            lblProduct.Text = "Product";
            // 
            // cmbProducts
            // 
            cmbProducts.FormattingEnabled = true;
            cmbProducts.Location = new Point(204, 169);
            cmbProducts.Name = "cmbProducts";
            cmbProducts.Size = new Size(348, 33);
            cmbProducts.TabIndex = 3;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(653, 69);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 25);
            lblQuantity.TabIndex = 4;
            lblQuantity.Text = "Quantity";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(764, 69);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(348, 31);
            txtQuantity.TabIndex = 5;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Location = new Point(653, 177);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(86, 25);
            lblUnitPrice.TabIndex = 6;
            lblUnitPrice.Text = "Unit Price";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(764, 169);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(348, 31);
            txtUnitPrice.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(76, 313);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(370, 313);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(673, 313);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(1000, 313);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(112, 34);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(76, 475);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1036, 225);
            dataGridView1.TabIndex = 12;
            // 
            // txtSalesDetailID
            // 
            txtSalesDetailID.Location = new Point(204, 265);
            txtSalesDetailID.Name = "txtSalesDetailID";
            txtSalesDetailID.Size = new Size(348, 31);
            txtSalesDetailID.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 271);
            label1.Name = "label1";
            label1.Size = new Size(115, 25);
            label1.TabIndex = 14;
            label1.Text = "SalesDetailID";
            // 
            // SalesDetails
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1384, 857);
            Controls.Add(label1);
            Controls.Add(txtSalesDetailID);
            Controls.Add(dataGridView1);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtUnitPrice);
            Controls.Add(lblUnitPrice);
            Controls.Add(txtQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(cmbProducts);
            Controls.Add(lblProduct);
            Controls.Add(cmbInvoices);
            Controls.Add(lblInvoice);
            Name = "SalesDetails";
            Text = "SalesDetails";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInvoice;
        private ComboBox cmbInvoices;
        private Label lblProduct;
        private ComboBox cmbProducts;
        private Label lblQuantity;
        private TextBox txtQuantity;
        private Label lblUnitPrice;
        private TextBox txtUnitPrice;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dataGridView1;
        private TextBox txtSalesDetailID;
        private Label label1;
    }
}
namespace WinFormsADO
{
    partial class ProductForm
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
            dgvProduct = new DataGridView();
            btnCancel = new Button();
            btnSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtproductname = new TextBox();
            txtquantity = new TextBox();
            txtprice = new TextBox();
            ColEdit = new DataGridViewButtonColumn();
            ColDelete = new DataGridViewButtonColumn();
            ColProductId = new DataGridViewTextBoxColumn();
            ColProductName = new DataGridViewTextBoxColumn();
            ColQuantity = new DataGridViewTextBoxColumn();
            ColPrice = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvProduct).BeginInit();
            SuspendLayout();
            // 
            // dgvProduct
            // 
            dgvProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProduct.Columns.AddRange(new DataGridViewColumn[] { ColEdit, ColDelete, ColProductId, ColProductName, ColQuantity, ColPrice });
            dgvProduct.Dock = DockStyle.Bottom;
            dgvProduct.Location = new Point(0, 192);
            dgvProduct.Name = "dgvProduct";
            dgvProduct.Size = new Size(800, 258);
            dgvProduct.TabIndex = 0;
            dgvProduct.CellContentClick += dgvProduct_CellContentClick;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(341, 130);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(441, 130);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(229, 9);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 3;
            label1.Text = "Product Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(229, 56);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 4;
            label2.Text = "Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(229, 100);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 5;
            label3.Text = "Price";
            // 
            // txtproductname
            // 
            txtproductname.Location = new Point(341, 7);
            txtproductname.Name = "txtproductname";
            txtproductname.Size = new Size(175, 23);
            txtproductname.TabIndex = 6;
            // 
            // txtquantity
            // 
            txtquantity.Location = new Point(341, 48);
            txtquantity.Name = "txtquantity";
            txtquantity.Size = new Size(175, 23);
            txtquantity.TabIndex = 7;
            // 
            // txtprice
            // 
            txtprice.Location = new Point(341, 92);
            txtprice.Name = "txtprice";
            txtprice.Size = new Size(175, 23);
            txtprice.TabIndex = 8;
            // 
            // ColEdit
            // 
            ColEdit.HeaderText = "Edit";
            ColEdit.Name = "ColEdit";
            ColEdit.Text = "Edit";
            ColEdit.UseColumnTextForButtonValue = true;
            // 
            // ColDelete
            // 
            ColDelete.HeaderText = "Delete";
            ColDelete.Name = "ColDelete";
            ColDelete.Text = "Delete";
            ColDelete.UseColumnTextForButtonValue = true;
            // 
            // ColProductId
            // 
            ColProductId.DataPropertyName = "ProductId";
            ColProductId.HeaderText = "Product ID";
            ColProductId.Name = "ColProductId";
            // 
            // ColProductName
            // 
            ColProductName.DataPropertyName = "ProductName";
            ColProductName.HeaderText = "Product Name";
            ColProductName.Name = "ColProductName";
            // 
            // ColQuantity
            // 
            ColQuantity.DataPropertyName = "Quantity";
            ColQuantity.HeaderText = "Quantity";
            ColQuantity.Name = "ColQuantity";
            // 
            // ColPrice
            // 
            ColPrice.DataPropertyName = "Price";
            ColPrice.HeaderText = "Price";
            ColPrice.Name = "ColPrice";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtprice);
            Controls.Add(txtquantity);
            Controls.Add(txtproductname);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(dgvProduct);
            Name = "ProductForm";
            Text = "ProductForm";
            Load += ProductForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProduct).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProduct;
        private Button btnCancel;
        private Button btnSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtproductname;
        private TextBox txtquantity;
        private TextBox txtprice;
        private DataGridViewButtonColumn ColEdit;
        private DataGridViewButtonColumn ColDelete;
        private DataGridViewTextBoxColumn ColProductId;
        private DataGridViewTextBoxColumn ColProductName;
        private DataGridViewTextBoxColumn ColQuantity;
        private DataGridViewTextBoxColumn ColPrice;
    }
}
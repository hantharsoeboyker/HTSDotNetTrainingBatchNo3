namespace WinFormsADO
{
    partial class SaleForm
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
            Cancel = new Button();
            Save = new Button();
            dgvSale = new DataGridView();
            ColSaleId = new DataGridViewTextBoxColumn();
            ColProductName = new DataGridViewTextBoxColumn();
            ColQuantity = new DataGridViewTextBoxColumn();
            ColPrice = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtProductName = new TextBox();
            txtQuantity = new TextBox();
            txtPrice = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvSale).BeginInit();
            SuspendLayout();
            // 
            // Cancel
            // 
            Cancel.Location = new Point(281, 137);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(75, 23);
            Cancel.TabIndex = 0;
            Cancel.Text = "&Cancel";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // Save
            // 
            Save.Location = new Point(378, 137);
            Save.Name = "Save";
            Save.Size = new Size(75, 23);
            Save.TabIndex = 1;
            Save.Text = "&Save";
            Save.UseVisualStyleBackColor = true;
            Save.Click += Save_Click;
            // 
            // dgvSale
            // 
            dgvSale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSale.Columns.AddRange(new DataGridViewColumn[] { ColSaleId, ColProductName, ColQuantity, ColPrice });
            dgvSale.Dock = DockStyle.Bottom;
            dgvSale.Location = new Point(0, 247);
            dgvSale.Name = "dgvSale";
            dgvSale.Size = new Size(800, 203);
            dgvSale.TabIndex = 2;
            // 
            // ColSaleId
            // 
            ColSaleId.DataPropertyName = "SaleId";
            ColSaleId.HeaderText = "SaleID";
            ColSaleId.Name = "ColSaleId";
            // 
            // ColProductName
            // 
            ColProductName.DataPropertyName = "ProductName";
            ColProductName.HeaderText = "ProductName";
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(171, 21);
            label1.Name = "label1";
            label1.Size = new Size(84, 15);
            label1.TabIndex = 3;
            label1.Text = "Product Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 59);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 4;
            label2.Text = "Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(171, 97);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 5;
            label3.Text = "Price";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(281, 21);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(172, 23);
            txtProductName.TabIndex = 6;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(281, 59);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(172, 23);
            txtQuantity.TabIndex = 7;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(281, 94);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(172, 23);
            txtPrice.TabIndex = 8;
            // 
            // SaleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvSale);
            Controls.Add(Save);
            Controls.Add(Cancel);
            Name = "SaleForm";
            Text = "SaleForm";
            Load += SaleForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSale).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Cancel;
        private Button Save;
        private DataGridView dgvSale;
        private DataGridViewTextBoxColumn ColSaleId;
        private DataGridViewTextBoxColumn ColProductName;
        private DataGridViewTextBoxColumn ColQuantity;
        private DataGridViewTextBoxColumn ColPrice;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtProductName;
        private TextBox txtQuantity;
        private TextBox txtPrice;
    }
}
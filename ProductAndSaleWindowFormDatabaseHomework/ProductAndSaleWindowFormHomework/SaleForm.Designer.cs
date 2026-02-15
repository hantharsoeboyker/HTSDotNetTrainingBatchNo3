namespace ProductAndSaleWindowFormHomework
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
            dgvSale = new DataGridView();
            ColSaleId = new DataGridViewTextBoxColumn();
            ColProductName = new DataGridViewTextBoxColumn();
            ColQuantity = new DataGridViewTextBoxColumn();
            ColPrice = new DataGridViewTextBoxColumn();
            txtProductName = new TextBox();
            txtQuantity = new TextBox();
            txtPrice = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSale).BeginInit();
            SuspendLayout();
            // 
            // dgvSale
            // 
            dgvSale.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSale.Columns.AddRange(new DataGridViewColumn[] { ColSaleId, ColProductName, ColQuantity, ColPrice });
            dgvSale.Dock = DockStyle.Bottom;
            dgvSale.Location = new Point(0, 234);
            dgvSale.Name = "dgvSale";
            dgvSale.Size = new Size(800, 216);
            dgvSale.TabIndex = 0;
            // 
            // ColSaleId
            // 
            ColSaleId.DataPropertyName = "SaleId";
            ColSaleId.HeaderText = "SaleId";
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
            // txtProductName
            // 
            txtProductName.Location = new Point(291, 12);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(209, 23);
            txtProductName.TabIndex = 1;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(291, 54);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(209, 23);
            txtQuantity.TabIndex = 2;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(291, 96);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(209, 23);
            txtPrice.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(188, 20);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 4;
            label1.Text = "ProductName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(188, 62);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 5;
            label2.Text = "Quantity";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(188, 99);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 6;
            label3.Text = "Price";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(305, 129);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(410, 129);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 8;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button2_Click;
            // 
            // SaleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtPrice);
            Controls.Add(txtQuantity);
            Controls.Add(txtProductName);
            Controls.Add(dgvSale);
            Name = "SaleForm";
            Text = "SaleForm";
            Load += SaleForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSale).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvSale;
        private DataGridViewTextBoxColumn ColSaleId;
        private DataGridViewTextBoxColumn ColProductName;
        private DataGridViewTextBoxColumn ColQuantity;
        private DataGridViewTextBoxColumn ColPrice;
        private TextBox txtProductName;
        private TextBox txtQuantity;
        private TextBox txtPrice;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCancel;
        private Button btnSave;
    }
}
using ProductDatabase.HomeWorkDbContextModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProductAndSaleWindowFormHomework
{
    public partial class SaleForm : Form
    {
        private readonly HomeWorkDbContext db = new HomeWorkDbContext();
        public SaleForm()
        {
            InitializeComponent();
            dgvSale.AutoGenerateColumns = false;
        }

        private void SaleForm_Load(object sender, EventArgs e)
        {
            Show();
        }

        private void Show()
        {
            dgvSale.DataSource =
                  db.TblSales
     .Where(s => s.DeleteFlag == true)
     .Join(
         db.TblProducts,
         sale => sale.ProductId,       // foreign key in TblSales
         product => product.ProductId, // primary key in TblProducts
         (sale, product) => new
         {
             SaleId = sale.SaleId,
             ProductName = product.ProductName,
             Quantity = sale.Quantity,
             Price = sale.Price
         }//create new join table
     )
     .ToList();

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            int quantity = int.Parse(txtQuantity.Text.Trim());
            decimal price1 = decimal.Parse(txtPrice.Text.Trim());
            decimal price = price1 * quantity;
            var product = db.TblProducts
    .FirstOrDefault(p => p.ProductName == productName && p.DeleteFlag == true);

            if (product == null)
            {
                MessageBox.Show("Product not found");
                return;
            }

            // Check stock before subtracting
            if (product.Quantity < quantity)
            {
                MessageBox.Show("Not enough stock available");
                return;
            }

            // Create sale record
            var sale = new TblSale()
            {
                ProductId = product.ProductId,
                Quantity = quantity,
                Price = price,
                CreatedDateTime = DateTime.Now,
                DeleteFlag = true
            };

            db.TblSales.Add(sale);

            // Subtract quantity from product table
            product.Quantity -= quantity;
            product.ModifiedDateTime = DateTime.Now;

            // Save both changes together
            int res = db.SaveChanges();
            MessageBox.Show(res > 0 ? "Sale recorded and stock updated" : "Operation failed");
            Show();
            Clear();


        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }
        private void Clear()
        {
            txtProductName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
        }
    }
}

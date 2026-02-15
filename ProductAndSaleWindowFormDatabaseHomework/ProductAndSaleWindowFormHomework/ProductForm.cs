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
    public partial class ProductForm : Form
    {
        private readonly HomeWorkDbContext db = new HomeWorkDbContext();
        private int editid = 0;
        public ProductForm()
        {
            InitializeComponent();
            dgvProduct.AutoGenerateColumns = false;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            ShowProducts();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            TextClear();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (editid == 0)
            {
                Save();
            }
            else
            { Edit(); }
            

            ShowProducts();
            TextClear();

        }
        private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            if (e.ColumnIndex == 0)//edit 
            {
                var name = dgvProduct.Rows[e.RowIndex].Cells["ColProductId"].Value;
                int id = Convert.ToInt32(name);
                var product = db.TblProducts.Where(x => x.ProductId == id).
                    FirstOrDefault(x => x.DeleteFlag == true);
                if (product == null)
                {
                    MessageBox.Show("Product not found.");
                    ShowProducts();
                    return;
                }
                txtProductName.Text=product.ProductName;
                txtQuantity.Text=product.Quantity.ToString();
                txtPrice.Text=product.Price.ToString();
                editid = id;
            }
            else if (e.ColumnIndex == 1) 
            {
                TextClear();
                var delres=MessageBox.Show("Are you sure want to delete?","Confirmation",
                    MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
               if(delres==DialogResult.OK)
                {
                   string delname= dgvProduct.Rows[e.RowIndex].Cells["ColProductId"].Value.ToString();
                   int delid = Convert.ToInt32(delname);
                    var res=db.TblProducts.Where(x => x.DeleteFlag == true).FirstOrDefault(x => x.ProductId == delid);
                    res.DeleteFlag = false;
                    res.ModifiedDateTime = DateTime.Now;
                    int delresult=db.SaveChanges();
                    MessageBox.Show(delresult > 0 ? "Deleting Success" : "Deleting Fail");
                    ShowProducts();
                }
            }


        }
        private void ShowProducts()
        {
            dgvProduct.DataSource = db.TblProducts.Where(x => x.DeleteFlag == true).ToList();
        }
        private void TextClear()
        {
            txtProductName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
        }
        private void Save()
        {
            string productName = txtProductName.Text.Trim();
            int quantity = Convert.ToInt32(txtQuantity.Text.Trim());
            decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
            var id = new TblProduct
            {
                ProductName = productName,
                Quantity = quantity,
                Price = price,
                DeleteFlag = true,
                CreatedDateTime = DateTime.Now
            };
            db.TblProducts.Add(id);
            int inres = db.SaveChanges();
            MessageBox.Show(inres > 0 ? "Product added successfully." : "Failed to add product.");
        }
        private void Edit()
        {
            string productName = txtProductName.Text.Trim();
            int quantity = Convert.ToInt32(txtQuantity.Text.Trim());
            decimal price = Convert.ToDecimal(txtPrice.Text.Trim());
            var edid=db.TblProducts.Where(x => x.DeleteFlag == true)
                .FirstOrDefault(x => x.ProductId == editid);
            edid.ProductName = productName;
            edid.Quantity = quantity;
            edid.Price = price;
            edid.ModifiedDateTime = DateTime.Now;
            int edres=db.SaveChanges();
            MessageBox.Show(edres > 0 ? "Updating Success" : "Updating Fail");
            editid = 0;

        }
       
        }
    }


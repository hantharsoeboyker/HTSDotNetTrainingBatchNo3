using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsADO;

public partial class SaleForm : Form
{
    public SaleForm()
    {
        InitializeComponent();
    }

    private void SaleForm_Load(object sender, EventArgs e)
    {
        Show();
    }
    private void Cancel_Click(object sender, EventArgs e)
    {
        Clear();
    }
    private void Save_Click(object sender, EventArgs e)
    {
        SqlConnectionStringBuilder sqlConnectionstringBuilder = new SqlConnectionStringBuilder();

        sqlConnectionstringBuilder.DataSource = ".";
        sqlConnectionstringBuilder.InitialCatalog = "HomeWork";
        sqlConnectionstringBuilder.UserID = "sa";
        sqlConnectionstringBuilder.Password = "sasa@123";
        sqlConnectionstringBuilder.TrustServerCertificate = true;

        SqlConnection db = new SqlConnection(sqlConnectionstringBuilder.ConnectionString);
        db.Open();
        string Query = "SELECT ProductId FROM Tbl_Product WHERE ProductName = @pname";
        int productId = 0;
        SqlCommand cmd = new SqlCommand(Query, db);
        cmd.Parameters.AddWithValue("@pname", txtProductName.Text.Trim());
        var getres=cmd.ExecuteScalar();
        if (getres != null)
        {
            productId = Convert.ToInt32(getres);
        }
        else
        {
            MessageBox.Show("Product not found!");
            return;
        }
        string insert = @"INSERT INTO Tbl_Sale
                              (ProductId, Quantity, Price, DeleteFlag, CreatedDateTime)
                              VALUES (@pid, @qty, @price, 1, GETDATE())";

        SqlCommand cmdInsert = new SqlCommand(insert, db);
        
            cmdInsert.Parameters.AddWithValue("@pid", productId);
            cmdInsert.Parameters.AddWithValue("@qty", txtQuantity.Text.Trim());
            cmdInsert.Parameters.AddWithValue("@price", txtPrice.Text.Trim());

            int rows = cmdInsert.ExecuteNonQuery();
        if (rows > 0)
        {
            // Step 3: Subtract quantity from product stock
            string updateProduct = @"UPDATE Tbl_Product
                                         SET Quantity = Quantity - @qty,
                                             ModifiedDateTime = GETDATE()
                                         WHERE ProductId = @pid AND DeleteFlag = 1";

            using (SqlCommand cmdUpdate = new SqlCommand(updateProduct, db))
            {
                cmdUpdate.Parameters.AddWithValue("@qty", txtQuantity.Text.Trim());
                cmdUpdate.Parameters.AddWithValue("@pid", productId);

                cmdUpdate.ExecuteNonQuery();
            }

            MessageBox.Show("Sale inserted and product stock updated successfully!");
        }
        else
        {
            MessageBox.Show("Insert failed.");
        }
      
        Show();
        Clear();
        }

    
    public void Show()
    {
        SqlConnectionStringBuilder sqlConnectionstringBuilder = new SqlConnectionStringBuilder();

        sqlConnectionstringBuilder.DataSource = ".";
        sqlConnectionstringBuilder.InitialCatalog = "HomeWork";
        sqlConnectionstringBuilder.UserID = "sa";
        sqlConnectionstringBuilder.Password = "sasa@123";
        sqlConnectionstringBuilder.TrustServerCertificate = true;

        SqlConnection db = new SqlConnection(sqlConnectionstringBuilder.ConnectionString);
        db.Open();
        string query = @"SELECT 
s.SaleId, 
p.ProductName, 
s.Quantity, 
s.Price 
FROM [dbo].[Tbl_Sale] s 
INNER JOIN [dbo].[Tbl_Product] p 
ON s.ProductId = p.ProductId 
WHERE s.DeleteFlag = 1";
        SqlDataAdapter adapter = new SqlDataAdapter(query, db);
        DataTable dt = new DataTable();
        adapter.Fill(dt);
        dgvSale.DataSource = dt;
    }


    public void Clear()
    {
        txtProductName.Clear();
        txtQuantity.Clear();
        txtPrice.Clear();
    }

   
}

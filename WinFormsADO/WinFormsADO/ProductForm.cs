using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsADO;

public partial class ProductForm : Form

{
    int editid = 0;
    public ProductForm()
    {
        InitializeComponent();
        dgvProduct.AutoGenerateColumns = false;
    }
   
    private void ProductForm_Load(object sender, EventArgs e)
    {

        Show();

    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        Clear();
    }
    private void btnSave_Click(object sender, EventArgs e)
    {
        if (editid > 0)
        {
            Edit();
        }
        else
        {
            Save();
        }
        Clear();
        Show();

    }
    private void dgvProduct_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex == -1) return;
        if (e.ColumnIndex == 0)//edit
        {
            var item = dgvProduct.Rows[e.RowIndex].Cells["ColProductId"].Value.ToString();
            int id = Convert.ToInt32(item);
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = ".";
            builder.InitialCatalog = "HomeWork";
            builder.UserID = "sa";
            builder.Password = "sasa@123";
            builder.TrustServerCertificate = true;
            string search = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreatedDateTime]
      ,[ModifiedDateTime]
  FROM [dbo].[Tbl_Product]
WHERE DeleteFlag=1 AND ProductId=@id";
            SqlConnection con = new SqlConnection(builder.ConnectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(search, con);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtproductname.Text = reader["ProductName"].ToString();
                txtquantity.Text = reader["Quantity"].ToString();
                txtprice.Text = reader["Price"].ToString();
                editid = id;
            }
            else
            {
                MessageBox.Show("Product Not Found");
            }
        }

        else if (e.ColumnIndex == 1) //delet

        {
            var res=MessageBox.Show("Are you Sure Want to Delete?", "Confirmation",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (res == DialogResult.OK) 
            {
                var delres = dgvProduct.Rows[e.RowIndex].Cells["ColProductId"].Value.ToString();
                int id = Convert.ToInt32(delres);
                string delete = @"UPDATE [dbo].[Tbl_Product]
   SET 
      [DeleteFlag] = 0
      
      ,[ModifiedDateTime] = GETDATE()
 WHERE DeleteFlag=1 AND ProductId=@id";
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
                builder.DataSource = ".";
                builder.InitialCatalog = "HomeWork";
                builder.UserID = "sa";
                builder.Password = "sasa@123";
                builder.TrustServerCertificate = true;
                SqlConnection con = new SqlConnection(builder.ConnectionString);
                con.Open();
                SqlCommand cmd = new SqlCommand(delete, con);
                cmd.Parameters.AddWithValue("@id",id);
                int message=cmd.ExecuteNonQuery();
                MessageBox.Show(message > 0 ? "Deleting Success" : "Deleting Fail");
                Show();

            }
        }
    }
    public void Clear()
    {
        txtproductname.Clear();
        txtquantity.Clear();
        txtprice.Clear();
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
        string query = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreatedDateTime]
      ,[ModifiedDateTime]
  FROM [dbo].[Tbl_Product]
WHERE DeleteFlag=1";
        SqlDataAdapter adapter = new SqlDataAdapter(query, db);
        DataTable dt = new DataTable();
        adapter.Fill(dt);
        dgvProduct.DataSource = dt;
    }
    public void Edit()
    {
        string ProName = txtproductname.Text.Trim();
        string Qty=txtquantity.Text.Trim();
        int pr = Convert.ToInt32(txtprice.Text.Trim());
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
        builder.DataSource = ".";
        builder.InitialCatalog = "HomeWork";
        builder.UserID = "sa";
        builder.Password = "sasa@123";
        builder.TrustServerCertificate=true;
        string update = @"UPDATE [dbo].[Tbl_Product]
   SET [ProductName] = @proname
      ,[Quantity] = @qty
      ,[Price] = @price
      ,[DeleteFlag] = 1
      ,[ModifiedDateTime] = GETDATE()
 WHERE ProductId=@id";
        SqlConnection con = new SqlConnection(builder.ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand(update, con);
        cmd.Parameters.AddWithValue("@proname", txtproductname.Text.Trim());
        cmd.Parameters.AddWithValue("@qty",txtquantity.Text.Trim());
        cmd.Parameters.AddWithValue("@price", txtprice.Text.Trim());
        cmd.Parameters.AddWithValue("@id", editid);
        int res=cmd.ExecuteNonQuery();
        editid = 0;
        MessageBox.Show(res>0?"Updating Success":"Updating Fail");
    }
    public void Save() {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
        builder.DataSource = ".";
        builder.InitialCatalog = "HomeWork";
        builder.UserID = "sa";
        builder.Password = "sasa@123";
        builder.TrustServerCertificate = true;
        string insert = @"INSERT INTO [dbo].[Tbl_Product]
           ([ProductName]
           ,[Quantity]
           ,[Price]
           ,[DeleteFlag]
           ,[CreatedDateTime]
           )
     VALUES
           (@productname
           ,@quantity
           ,@price
           ,1
           ,GETDATE()
           )";
        SqlConnection con = new SqlConnection(builder.ConnectionString);
        con.Open();
        SqlCommand cmd = new SqlCommand(insert, con);
        cmd.Parameters.AddWithValue("@productname", txtproductname.Text.Trim());
        cmd.Parameters.AddWithValue("@quantity", Convert.ToInt32(txtquantity.Text.Trim()));
        cmd.Parameters.AddWithValue("@price", Convert.ToDecimal(txtprice.Text.Trim()));
        int res = cmd.ExecuteNonQuery();
        con.Close();
        MessageBox.Show(res > 0 ? "Insert Successful" : "Insert Fail");
    }
    
}

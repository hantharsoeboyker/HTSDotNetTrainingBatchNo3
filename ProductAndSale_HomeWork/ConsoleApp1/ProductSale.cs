using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductandSaleAdoDotNet
{
    public class ProductSale
    {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog= "HomeWork",
            UserID="sa",
            Password="sasa@123",
            TrustServerCertificate= true
        };
        public void view() {
            SqlConnection connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            string select = @"SELECT Tbl_Sale.SaleId,Tbl_Product.ProductName,Tbl_Sale.Quantity,Tbl_Sale.Price 
        From Tbl_Product
        FULl JOIN Tbl_Sale ON Tbl_Product.ProductId=Tbl_Sale.ProductId
       
        WHERE Tbl_Sale.DeleteFlag=1
 ORDER BY Tbl_Sale.SaleId";
            SqlCommand cmd=new SqlCommand(select, connection);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            Console.WriteLine($"{"No",-5}|{"Name",-25}|{"Quantity",-10}|{"Price",-10}");
            Console.WriteLine(new string('-', 50));
            foreach(DataRow dr in dt.Rows)
            {
                
                Console.WriteLine($"{dr["SaleId"],-5}|{dr["ProductName"],-25}|{dr["Quantity"],-10}|{dr["Price"],-10}");

            }

        }
        public void Create() {
            SqlConnection connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            int saleQuantity = 7;
            string checkStock = @"SELECT Quantity 
FROM Tbl_Product 
WHERE ProductId = 10"; 
            SqlCommand checkCmd = new SqlCommand(checkStock, connection); 
            int availableQty = Convert.ToInt32(checkCmd.ExecuteScalar());
            if (availableQty >= saleQuantity)
            {
                decimal pirce = saleQuantity * 9000;
                string insertSale = @"INSERT 
INTO Tbl_Sale (ProductId, Quantity, Price, DeleteFlag, CreatedDateTime) 
VALUES (10, @Quantity, @Price, 0, GETDATE())"; 
                SqlCommand insertCmd = new SqlCommand(insertSale, connection); 
                
                insertCmd.Parameters.AddWithValue("@Quantity", saleQuantity); 
                insertCmd.Parameters.AddWithValue("@Price", pirce); 
                int row = insertCmd.ExecuteNonQuery();
                if (row > 0)
            {
                    string updateStock = @"UPDATE Tbl_Product 
SET Quantity = Quantity - @SaleQuantity
    ,ModifiedDateTime = GETDATE()
WHERE ProductId = 10"; 
                    SqlCommand updateCmd = new SqlCommand(updateStock, connection); 
                    updateCmd.Parameters.AddWithValue("@saleQuantity", saleQuantity);
                    updateCmd.ExecuteNonQuery();
                    Console.WriteLine("Sale recorded and stock updated successfully.");
                }
                else { Console.WriteLine("Sale insertion failed."); }
            }
            else { Console.WriteLine("Not enough stock available. Current stock: " + availableQty); }
            connection.Close();

        }
        
        



    }
}

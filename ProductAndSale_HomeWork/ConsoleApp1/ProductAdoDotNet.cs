using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductandSaleAdoDotNet
{
    public class ProductAdoDotNet
    {
        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog= "HomeWork",
            UserID ="sa",
            Password="sasa@123",
            TrustServerCertificate= true
        };
        public void View() 
        {
            SqlConnection connection=new SqlConnection(builder.ConnectionString);
            connection.Open();
            string select = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreatedDateTime]
      ,[ModifiedDateTime]
  FROM [dbo].[Tbl_Product]
WHERE DeleteFlag=1";
            SqlCommand cmd = new SqlCommand(select, connection);
            SqlDataReader reader = cmd.ExecuteReader();
            
            Console.WriteLine($"{"No",-5}|{"ProductName",-25}|{"Quantity",-10}|" +
                $"{"Price",-10}");
            Console.WriteLine(new string('-', 50));
           while (reader.Read())
            {
                Console.WriteLine($"{reader["ProductId"],-5}|{reader["ProductName"],-25}|" +
                    $"{reader["Quantity"],-10}|{reader["Price"]}");
            }
            connection.Close();
        }
        public void Create() 
        { 
            SqlConnection connection=new SqlConnection(builder.ConnectionString);
            connection.Open();
            string create = @"INSERT INTO [dbo].[Tbl_Product]
           ([ProductName]
           ,[Quantity]
           ,[Price]
           ,[DeleteFlag]
           ,[CreatedDateTime]
           )
     VALUES
           ('White Rice'
           ,30
           ,3000
           ,1
           ,GETDATE()
           )";
            SqlCommand cmd = new SqlCommand(create, connection);
            int result = cmd.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine(result > 0 ? "Inserting Successful" : "Inserting Failed");
        }
        public void Update() 
        {
            SqlConnection connection = new SqlConnection(builder.ConnectionString);
            connection.Open();
            string update = @"UPDATE [dbo].[Tbl_Product]
   SET [ProductName] = 'Brown Rice'
      ,[Quantity] = 20
      ,[Price] = 2000
      
      
      ,[ModifiedDateTime] = GETDATE()
 WHERE ProductId=11";
            SqlCommand cmd = new SqlCommand(update, connection);
            int upresult=cmd.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine(upresult > 0 ? "Updating Successful" : "Updating Failed");


        }
        public void Delete() { 
        SqlConnection connection=new SqlConnection(builder.ConnectionString);
            connection.Open();
            string delete = @"UPDATE [dbo].[Tbl_Product]
   SET 
      [DeleteFlag] = 0
      
      ,[ModifiedDateTime] = GETDATE() WHERE ProductId=11";
            SqlCommand cmd = new SqlCommand(delete, connection);
            int delresult = cmd.ExecuteNonQuery();
            connection.Close();
            Console.WriteLine(delresult > 0 ? "Deleting Successful" : "Deleting Failed");
        }

    }
}

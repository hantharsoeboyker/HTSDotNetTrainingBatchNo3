using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace ProductandSaleDapper
{
    public class ProductDapper
    {
        SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "HomeWork",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };
        public void view()
        {
            using (IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                string view = @"SELECT [ProductId]
      ,[ProductName]
      ,[Quantity]
      ,[Price]
      ,[DeleteFlag]
      ,[CreatedDateTime]
      ,[ModifiedDateTime]
  FROM [dbo].[Tbl_Product]
WHERE DeleteFlag=1";
                List<Product> lst = db.Query<Product>(view).ToList();

                Console.WriteLine($"{"No",-5}|{"ProductName",-25}|{"Quantity",-10}|{"Price",-10}");
                Console.WriteLine(new string('-', 50));

                foreach (var item in lst)
                {
                    Console.WriteLine($"{item.ProductId,-5}|{item.ProductName,-25}|{item.Quantity,-10}|{item.Price,-10}");
                }
            }
        }
        public void create() 
        {
            using (IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                string insert = @"INSERT INTO [dbo].[Tbl_Product]
           ([ProductName]
           ,[Quantity]
           ,[Price]
           ,[DeleteFlag]
           ,[CreatedDateTime]
           )
     VALUES
           ('Durains'
           ,10
           ,15000
           ,1
           ,GETDATE()
           )
";
               int res= db.Execute(insert);
                Console.WriteLine(res > 0 ? "Insert successfully" : "Insert failed");
            }
        
        }
        public void update() {
            using (IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                string update = @"UPDATE [dbo].[Tbl_Product]
   SET [ProductName] = 'Tobacco'
      ,[Quantity] = 5
      ,[Price] = 2000
      ,[DeleteFlag] = 1
      
      ,[ModifiedDateTime] = GETDATE()
 WHERE ProductId = 8
";
                int res = db.Execute(update);
                Console.WriteLine(res > 0 ? "Update successfully" : "Update failed");
            }
        }
        public void delete() {
            using (IDbConnection db = new SqlConnection(sqlConnectionStringBuilder.ConnectionString))
            {
                db.Open();
                string delete = @"UPDATE [dbo].[Tbl_Product]
   SET 
      [DeleteFlag] = 0
      
      ,[ModifiedDateTime] = GETDATE()
 WHERE ProductId = 7
";
                int res = db.Execute(delete);
                Console.WriteLine(res > 0 ? "Delete successfully" : "Delete failed");
            }
        }
    }
    // Product DTO
    [Table("Tbl_Product")]
    public class Product
    {
        public int ProductId { get; set; } // Identity, PK
        public string ProductName { get; set; } // varchar(50), not null
        public int Quantity { get; set; } // int, not null
        public decimal Price { get; set; } // decimal(18,0), not null
        public bool DeleteFlag { get; set; } // bit, not null
        public DateTime CreatedDateTime { get; set; } // datetime, not null
        public DateTime? ModifiedDateTime { get; set; } // datetime, nullable }

    }
}

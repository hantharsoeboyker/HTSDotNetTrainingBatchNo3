using Dapper;
using Dapper.Contrib.Extensions;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace ProductandSaleDapper
{
    public class SaleDapper
    {
        SqlConnectionStringBuilder connectionstringBuilder = new SqlConnectionStringBuilder()
        {
            DataSource = ".",
            InitialCatalog = "HomeWork",
            UserID = "sa",
            Password = "sasa@123",
            TrustServerCertificate = true
        };

        // View products
        public void View()
        {
            using (IDbConnection db = new SqlConnection(connectionstringBuilder.ConnectionString))
            {
                db.Open();
                string query = @"SELECT [ProductId]
                                        ,[ProductName]
                                        ,[Quantity]
                                        ,[Price]
                                        ,[DeleteFlag]
                                        ,[CreatedDateTime]
                                        ,[ModifiedDateTime]
                                 FROM [dbo].[Tbl_Product]
                                 WHERE DeleteFlag = 1";

                List<Tbl_ProductDTO> lst = db.Query<Tbl_ProductDTO>(query).ToList();

                Console.WriteLine($"{"No",-5}|{"ProductName",-25}|{"Quantity",-10}|{"Price",-10}");
                Console.WriteLine(new string('-', 50));

                foreach (var item in lst)
                {
                    Console.WriteLine($"{item.ProductId,-5}|{item.ProductName,-25}|{item.Quantity,-10}|{item.Price,-10}");
                }
            }
        }

        // Create sale
        public void Create()
        {
            using (IDbConnection db = new SqlConnection(connectionstringBuilder.ConnectionString))
            {
                db.Open();
                int saleQuantity = 7;

                // Step 1: Load product
                var product = db.QueryFirstOrDefault<Tbl_ProductDTO>(
                    "SELECT * FROM Tbl_Product WHERE ProductId = @ProductId",
                    new { ProductId = 10 });

                if (product != null && product.Quantity >= saleQuantity)
                {
                    decimal price = saleQuantity * 9000;

                    // Step 2: Insert sale
                    var sale = new Sale
                    {
                        ProductId = product.ProductId,
                        Quantity = saleQuantity,
                        Price = price,
                        DeleteFlag = true,
                        CreatedDateTime = DateTime.Now
                    };

                    long saleId = db.Insert(sale); // Dapper.Contrib method

                    if (saleId > 0)
                    {
                        // Step 3: Update product stock
                        product.Quantity -= saleQuantity;
                        product.ModifiedDateTime = DateTime.Now;

                        db.Update(product); // Dapper.Contrib method

                        Console.WriteLine("Sale recorded and stock updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Sale insertion failed.");
                    }
                }
                else
                {
                    Console.WriteLine("Not enough stock available. Current stock: " + product?.Quantity);
                }
            }
        }
    }

    // Product DTO
    [Table("Tbl_Product")]
    public class Tbl_ProductDTO
    {
        [Key] // Identity column
        public int ProductId { get; set; }

        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public bool DeleteFlag { get; set; }
        public DateTime CreatedDateTime { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }

    // Sale DTO
    [Table("Tbl_Sale")]
    public class Sale
    {
        [Key] // Identity column
        public int SaleId { get; set; }

        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public bool DeleteFlag { get; set; }
        public DateTime CreatedDateTime { get; set; }
    }
}

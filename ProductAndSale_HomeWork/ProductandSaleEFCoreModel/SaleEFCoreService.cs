using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductandSaleEFCoreModel
{
    public class SaleEFCoreService
    {
        private readonly SaleDBContext db;
        public SaleEFCoreService()
            {
                db=new SaleDBContext();
            }
        public void view()
        {
            var item = db.ProdcutDTOS.Where(s => s.DeleteFlag == true).ToList();
            Console.WriteLine($"{"No",-5}|{"Name",-25}|{"Quantity",-10}|{"Price",-10}");
            Console.WriteLine(new string('-', 50));
            for (int i = 0; i < item.Count; i++) 
            {
                Console.WriteLine($"{item[i].ProductId,-5}|{item[i].ProductName,-25}|" +
                    $"{item[i].Quantity,-10}|{item[i].Price,-10}");
            }

        }
        public void create( )
        {
            int productId = 4;
            int saleQuantity = 3;
            // Find the product by ID
            var product = db.ProdcutDTOS.FirstOrDefault(p => p.ProductId == productId 
            && p.DeleteFlag == true);

            if (product == null)
            {
                Console.WriteLine("Product not found or deleted.");
                return;
            }

            // Check if enough quantity exists
            if (product.Quantity < saleQuantity)
            {
                Console.WriteLine("Not enough quantity available.");
                return;
            }

            // Create sale record
            var sale = new Tbl_Sale()
            {
                ProductId = productId,
                Quantity = saleQuantity,
                Price = saleQuantity * product.Price,
                DeleteFlag = true,
                CreatedDateTime = DateTime.Now
            };

            db.Sales.Add(sale);

            // Subtract from product quantity
            product.Quantity -= saleQuantity;

            // Save changes
            int result = db.SaveChanges();
            Console.WriteLine(result > 0 ? "Sale recorded successfully." : "Sale failed.");
        }

    }
}

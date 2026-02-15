using ProductDatabase.HomeWorkDbContextModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAndSaleDataBaseFirst
{
    public class SaleDataBaseFirsrService
    {
        private readonly HomeWorkDbContext db;
        public SaleDataBaseFirsrService()
        {
            db = new HomeWorkDbContext();
        }
        public void view()
        {
            var lst = db.TblSales
             .Where(s => s.DeleteFlag == true)
             .Join(db.TblProducts,
                   s => s.ProductId,
                   p => p.ProductId,
                   (s, p) => new
                   {
                       s.SaleId,
                       p.ProductName,
                       s.Quantity,
                       s.Price
                   });

            Console.WriteLine($"{ "No",-5}|{ "ProductName",-25}|{"Quantity",-10}|{"Price",-10} ");
            Console.WriteLine(new string('-', 50));
            foreach (var item in lst)
            {
                Console.WriteLine($"{item.SaleId,-5}|{item.ProductName,-25}|{item.Quantity,-10}|{item.Price,-10}");
            }

        }
        public void create()
        {
            int Prodid = 14;
            int saleQuty = 10;
            var avaiquty= db.TblProducts.FirstOrDefault(x=>x.ProductId==Prodid && x.DeleteFlag==true);
            if (avaiquty ==null )
            {
                Console.WriteLine("Product Not Found");
            }
            else
            {
                var qty = db.TblProducts.FirstOrDefault(x => x.ProductId == Prodid);
                if (qty.Quantity < saleQuty)
                {
                    Console.WriteLine("Quantity is Not Enough forSale");
                }
                else
                {
                    var insert = new TblSale()
                    {
                    ProductId=Prodid,
                    Quantity=saleQuty,
                    Price=saleQuty*700,
                    DeleteFlag=true,
                    CreatedDateTime=DateTime.Now
                    };
                    db.TblSales.Add(insert);
                    qty.Quantity -= saleQuty;
                    int saleres=db.SaveChanges();
                    Console.WriteLine(saleres > 0 ? "Sale Success" : "Sale Fail");
                    
                        
                }

            }
        }
    }
}

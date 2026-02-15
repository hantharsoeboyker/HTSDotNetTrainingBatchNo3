using ProductDatabase.HomeWorkDbContextModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAndSaleDataBaseFirst
{
    public class ProductDataBaseFirstService
    {
        private readonly HomeWorkDbContext db;
        public ProductDataBaseFirstService()
        {
            db = new HomeWorkDbContext();
        }
        public void view()
        {
            var lst=db.TblProducts.Where(x => x.DeleteFlag == true).ToList();
            Console.WriteLine($"{"No",-5}|{"ProductName",-25}|{"Quantity",-10}|{"Price",-10}");
            Console.WriteLine(new string('-', 50));
            for (int i = 0; i < lst.Count; i++)
            {
                Console.WriteLine($"{lst[i].ProductId,-5}|{lst[i].ProductName,-25}|{lst[i].Quantity,-10}|" +
                    $"{lst[i].Price,-10}");
            }
        }
        public void create()
        {
            var create = new TblProduct()
            {
                ProductName = "Lettuce",
                Quantity = 20,
                Price= 700,
                DeleteFlag=true,
                CreatedDateTime = DateTime.Now

            };
            db.TblProducts.Add(create);
            int createres=db.SaveChanges();
            Console.WriteLine(createres > 0 ? "Inserting Success" : "Inserting Fail");
        }
        public void update()
        {
            var update=db.TblProducts.FirstOrDefault(x => x.ProductId == 3);
            if (update != null)
            {
                update.Price = 4500;
                update.ModifiedDateTime= DateTime.Now;
            }
            else 
            {
                Console.WriteLine("Item not found");
            }
           int updres= db.SaveChanges();
            Console.WriteLine(updres > 0 ? "Updating Success" : "Updating Fail");
        }
        public void delete()
        {
           var lst=db.TblProducts.FirstOrDefault(x => x.ProductId == 3);
            if( lst != null)
            { 
             lst.DeleteFlag = false;
             lst.ModifiedDateTime= DateTime.Now;
            }
            else 
            {
                Console.WriteLine("Item not found");
            }
            int delres=db.SaveChanges();
            Console.WriteLine(delres > 0 ? "Deleting Success" : "Deleting Fail");
        }
    }
}

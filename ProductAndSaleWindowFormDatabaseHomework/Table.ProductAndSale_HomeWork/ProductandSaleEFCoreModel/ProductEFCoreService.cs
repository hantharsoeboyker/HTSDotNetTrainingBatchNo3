using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductandSaleEFCoreModel
{
    public class ProductEFCoreService
    {
        private readonly ProductDBContext db;
        public  ProductEFCoreService()
        {
            db = new ProductDBContext();
        }
        public void view() 
        {
            var lst=db.Products.Where(p => p.DeleteFlag == true).ToList();
            Console.WriteLine($"{"No",-5}|{"ProductName",-25}|{"Quantity",-10}|{"Price",-10}");
            Console.WriteLine(new string('-', 50));
            for(int i = 0; i < lst.Count; i++)
            {
                Console.WriteLine($"{lst[i].ProductId,-5}|{lst[i].ProductName,-25}|{lst[i].Quantity,-10}|{lst[i].Price,-10}"); 
            }
        }
        public void create() 
        {
            var item = new Tbl_Product() 
            { 
                ProductName="Flour",
                Quantity=15,
                Price=15000,
                DeleteFlag=true,
                CreatedDateTime=DateTime.Now
            };
            db.Products.Add(item);
            int result=db.SaveChanges();
            Console.WriteLine(result > 0 ? "Inserting Success" : "Inserting Failed");

        }
        public void update()
        {
            var item=db.Products.FirstOrDefault(p => p.ProductId == 4);
            if (item != null)
            {
                item.Quantity = 20;
                item.Price = 4500;
                item.ModifiedDateTime = DateTime.Now;
            }
            else 
            { 
                Console.WriteLine("Product not found");
                
            }
           int result= db.SaveChanges();
            Console.WriteLine(result>0?"Updating Success" : "Updating Failed");

        }
        public void delete()
        {
           var item= db.Products.Where(p => p.ProductId == 7).FirstOrDefault();
            if (item != null)
            {
                item.DeleteFlag = false;
            }
            else 
            {
                Console.WriteLine("Product not Found");
            }
           int result= db.SaveChanges();
            Console.WriteLine(result > 0 ? "Deleting Success" : "Deleting Failed");
        }
    }
}

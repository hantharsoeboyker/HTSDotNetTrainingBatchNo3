using Microsoft.AspNetCore.Mvc;
using ProductDatabase.HomeWorkDbContextModels;
using ProductWebApplication.DTO;

namespace ProductWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "sales")]
    public class Sale : Controller
    {

        private readonly HomeWorkDbContext db = new HomeWorkDbContext();
        [HttpGet]
        public IActionResult GetSales()
        {
            var result = (from s in db.TblSales
                          join p in db.TblProducts
                          on s.ProductId equals p.ProductId
                          where s.DeleteFlag == true && p.DeleteFlag == true
                          orderby s.SaleId descending
                          select new
                          {
                              s.SaleId,
                              p.ProductName,
                              s.Quantity,
                              s.Price
                          })
                          .Take(10)
                          .ToList();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetSaleById(int id)
        {
            var result = (from s in db.TblSales
                          join p in db.TblProducts
                          on s.ProductId equals p.ProductId
                          where s.SaleId == id && s.DeleteFlag == true && p.DeleteFlag == true
                          select new
                          {
                              s.SaleId,
                              p.ProductName,
                              s.Quantity,
                              s.Price
                          })
                          .FirstOrDefault();

            if (result == null)
            {
                return NotFound("Sale record not found");
            }

            return Ok(result);
        }
        [HttpPost]
        public IActionResult AddSale(SaleRequestDTO saleRequestDTO)
        {
            // Step 1: Find product by name
            var product = db.TblProducts
                            .FirstOrDefault(p => p.ProductName == saleRequestDTO.ProductName
                                                 && p.DeleteFlag == true);

            if (product == null)
            {
                return NotFound("Product not found");
            }

            // Step 2: Create sale record using existing product
            var sale = new TblSale
            {
                ProductId = product.ProductId,
                Quantity = saleRequestDTO.Quantity,
                Price = saleRequestDTO.Price, // or product.Price if you want to use product's price
                DeleteFlag = true,
                CreatedDateTime = DateTime.Now
            };

            db.TblSales.Add(sale);
            int i = db.SaveChanges();

            return Ok(i > 0 ? "Sale Inserted Successfully" : "Sale Insert Failed");
        }

    }
}

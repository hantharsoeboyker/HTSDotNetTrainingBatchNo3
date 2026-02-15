using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductDatabase.HomeWorkDbContextModels;
using ProductWebApplication.DTO;

namespace ProductWebApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [ApiExplorerSettings(GroupName = "products")]
    public class Product : ControllerBase
    {
        private readonly HomeWorkDbContext db = new HomeWorkDbContext();
        [HttpGet]
        public IActionResult Get()
        {
            var lst = db.TblProducts.OrderByDescending(x => x.ProductId).
                Where(x => x.DeleteFlag == true).Take(10).ToList();
            return Ok(lst);
        }
        [HttpGet("{id}")]
        public IActionResult Getid(int id)
        {
            var lst = db.TblProducts.OrderByDescending(x => x.ProductId==id).
                Where(x => x.DeleteFlag == true).ToList();
            if(lst is null)
            {
                return NotFound("Product Not Found");
            }
            return Ok(lst);
        }
        [HttpPost]
        public IActionResult Post(ProductRequestDTO productRequestDTO)
        {
            db.TblProducts.Add(new TblProduct
            {
                ProductName = productRequestDTO.ProductName,
                Quantity = productRequestDTO.Quantity,
                Price = productRequestDTO.Price,
                DeleteFlag = true,
                CreatedDateTime = DateTime.Now,
            });
            int i = db.SaveChanges();
            return Ok(i > 0 ? "Inserting Success" : "Inserting Fail");
        }
        [HttpPut("{id}")]
        public IActionResult Put(ProductPutDTO productputDTO,int id) 
        {
           var item= db.TblProducts.Where(x => x.DeleteFlag == true)
                .FirstOrDefault(x => x.ProductId == id);
            if(item == null)
            {
                return NotFound("Product Not Found");
            }
            item.ProductName= productputDTO.ProductName;
            item.Quantity= productputDTO.Quantity;
            item.Price = productputDTO.Price;
            item.ModifiedDateTime = DateTime.Now;
           int i= db.SaveChanges();
            return Ok(i>0?"Updating Success":"Updating Fail"); 
        }
        [HttpPatch("{id}")]
        public IActionResult Patch(ProductPatchDTO productpatchDto,int id)
        {
            var item = db.TblProducts.FirstOrDefault(x => x.ProductId == id);
            if (item is null)
            {
                return NotFound("Product Not Found");
            }
            if (!string.IsNullOrEmpty(productpatchDto.ProductName))
                item.ProductName =productpatchDto.ProductName;
            if (productpatchDto.Quantity is not null && productpatchDto.Quantity > 0)
                item.Quantity= productpatchDto.Quantity ?? 0;
            
            if (productpatchDto.Price is not null && productpatchDto.Price > 0)
                item.Price = productpatchDto.Price ?? 0;
            item.ModifiedDateTime = DateTime.Now;
            int patchres = db.SaveChanges();
            return Ok(patchres> 0 ? "Patching Success" : "Patching Fail");
        }
        [HttpDelete("{id}")]
        public IActionResult delete(int id)
        {
            var item=db.TblProducts.Where(x => x.DeleteFlag == true).FirstOrDefault(x => x.ProductId == id);
            if(item is null)
            {
                return NotFound("Product Not Found");
               
            }
            item.DeleteFlag=false;
            item.ModifiedDateTime = DateTime.Now;
            int i = db.SaveChanges();
            return Ok(i>0?"Deleting Success":"Deleting Fail");
        }
    }
}

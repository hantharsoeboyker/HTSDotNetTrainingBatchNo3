using Microsoft.AspNetCore.Http.HttpResults;
using MinimalProductandSaleApi.DTO;
using ProductDatabase.HomeWorkDbContextModels;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();
app.MapGet("/Product", () => { 
    HomeWorkDbContext dbContext = new HomeWorkDbContext();
   var lst= dbContext.TblProducts.Where(x => x.DeleteFlag == true)
    .OrderByDescending(x=>x.ProductId).ToList();
    return Results.Ok(lst);
}).WithName("GetPrdouct")
.WithOpenApi();
app.MapGet("/Product/{id}", (int id) =>
{
    HomeWorkDbContext dbcontext = new HomeWorkDbContext();
    var item=dbcontext.TblProducts.Where(x => x.DeleteFlag == true).FirstOrDefault(x => x.ProductId == id);
    if(item is null)
    {
        return Results.NotFound("Product Not Found");
    }
    return Results.Ok(item);
}).WithName("GetPrdouctId")
.WithOpenApi();
app.MapPost("/Product",(ProductRequestDTO productrequestDTO) =>{
    HomeWorkDbContext dbContext = new HomeWorkDbContext();
    var insert=new TblProduct { 
    ProductName=productrequestDTO.ProductName,
    Quantity=productrequestDTO.Quantity,
    Price=productrequestDTO.Price,
    DeleteFlag=true,
    CreatedDateTime=DateTime.Now};
    dbContext.TblProducts.Add(insert);
    int id=dbContext.SaveChanges();
    return Results.Ok(id > 0 ? "Inserting Success" : "Inserting Fail");
}).WithName("CreateProduct")
.WithOpenApi();
app.MapPut("/Product/{id}", (ProductPutDTO productputDto, int id) =>
{
    HomeWorkDbContext dbcontext = new HomeWorkDbContext();
    var item=dbcontext.TblProducts.Where(x => x.ProductId == id)
    .FirstOrDefault(x => x.DeleteFlag == true);
    if(item is null)
    {
        return Results.NotFound("Product Not Found");
    }
    item.ProductName = productputDto.ProductName;
    item.Quantity = productputDto.Quantity;
    item.Price = productputDto.Price;
    item.ModifiedDateTime = DateTime.Now;
   int res= dbcontext.SaveChanges();
    return Results.Ok(res > 0 ? "Updating Success" : "Updating Fail");

}).WithName("UpdateProduct")
.WithOpenApi();
app.MapPatch("/Product/{id}",(ProductPatchDTO productpatchDTO,int id)=>{
    HomeWorkDbContext dbcontext = new HomeWorkDbContext();
    var item = dbcontext.TblProducts.Where(x => x.DeleteFlag == true).FirstOrDefault(x => x.ProductId == id);
    if(item is null)
    {
        return Results.NotFound("Product Not Found");
    }
    if (!string.IsNullOrEmpty(item.ProductName))
        item.ProductName = productpatchDTO.ProductName;
    if (item.Quantity != null && item.Quantity > 0)
        item.Quantity = productpatchDTO.Quantity ?? 0;
    if (item.Price != null && item.Price > 0)
        item.Price = productpatchDTO.Price ?? 0;
    item.ModifiedDateTime = DateTime.Now;
    int res=dbcontext.SaveChanges();
            return Results.Ok(res>0?"Updating Success":"Updating Fail");
    })
.WithName("UpdateProductId")
.WithOpenApi();
app.MapDelete("/Product/{Id}", (int id) => {
    HomeWorkDbContext dbcontext = new HomeWorkDbContext();
    var item = dbcontext.TblProducts.Where(x => x.DeleteFlag == true).FirstOrDefault(x => x.ProductId == id);
    if (item is null)
    {
        return Results.NotFound("Product Not Found");
    }
    item.DeleteFlag=false;
    item.ModifiedDateTime = DateTime.Now;
    int res=dbcontext.SaveChanges();
    return Results.Ok(res>0?"Deleting Suucess":"Deleting Fail");
})
    .WithName("DeleteProduct")
    .WithOpenApi();
// Get all sales
app.MapGet("/Sale", () =>
{
    using var db = new HomeWorkDbContext();
    var result = (from s in db.TblSales
                  join p in db.TblProducts on s.ProductId equals p.ProductId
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

    return Results.Ok(result);
})
.WithName("GetSales")
.WithOpenApi();

// Get sale by id
app.MapGet("/Sale/{id}", (int id) =>
{
    HomeWorkDbContext db = new HomeWorkDbContext();
    var result = (from s in db.TblSales
                  join p in db.TblProducts on s.ProductId equals p.ProductId
                  where s.SaleId == id && s.DeleteFlag == true && p.DeleteFlag == true
                  select new
                  {
                      s.SaleId,
                      p.ProductName,
                      s.Quantity,
                      s.Price
                  })
                  .FirstOrDefault();

    return result is null ? Results.NotFound("Sale record not found") : Results.Ok(result);
})
.WithName("GetSaleById")
.WithOpenApi();

// Add sale based on existing product name
app.MapPost("/Sale", (SaleRequestDTO saleRequestDTO) =>
{
    HomeWorkDbContext db = new HomeWorkDbContext();
    var product = db.TblProducts
                    .FirstOrDefault(p => p.ProductName == saleRequestDTO.ProductName
                                         && p.DeleteFlag == true);

    if (product == null)
    {
        return Results.NotFound("Product not found");
    }

    var sale = new TblSale
    {
        ProductId = product.ProductId,
        Quantity = saleRequestDTO.Quantity,
        Price = saleRequestDTO.Price,
        DeleteFlag = true,
        CreatedDateTime = DateTime.Now
    };

    db.TblSales.Add(sale);
    int i = db.SaveChanges();

    return Results.Ok(i > 0 ? "Sale Inserted Successfully" : "Sale Insert Failed");
})
.WithName("CreateSale")
.WithOpenApi();

app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

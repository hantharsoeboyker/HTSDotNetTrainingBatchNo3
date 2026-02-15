using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Define multiple Swagger docs
    c.SwaggerDoc("products", new OpenApiInfo
    {
        Title = "Products API",
        Version = "v1"
    });

    c.SwaggerDoc("sales", new OpenApiInfo
    {
        Title = "Sales API",
        Version = "v1"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Add multiple Swagger endpoints
        c.SwaggerEndpoint("/swagger/products/swagger.json", "Products API v1");
        c.SwaggerEndpoint("/swagger/sales/swagger.json", "Sales API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

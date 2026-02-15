namespace ProductWebApplication.DTO;

public class ProductRequestDTO
{
   

    public string ProductName { get; set; } 

    public int Quantity { get; set; }

    public decimal Price { get; set; }

   
}
public class ProductPutDTO
{
   

    public string ProductName { get; set; }

    public int Quantity { get; set; }

    public decimal Price { get; set; }


}
public class ProductPatchDTO
{
   
    public string? ProductName { get; set; } 

    public int? Quantity { get; set; }

    public decimal? Price { get; set; }

   
}

namespace MinimalProductandSaleApi.DTO
{
    // DTO definition
    public class ProductRequestDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    public class ProductPutDTO
    {
        public int ProductId { get; set; }       // required to identify which product to update
        public string ProductName { get; set; }  // optional if you want to allow renaming
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
    public class ProductPatchDTO
    {
        public int ProductId { get; set; }             // required to identify the product
        public string? ProductName { get; set; }       // optional
        public int? Quantity { get; set; }             // optional
        public decimal? Price { get; set; }            // optional
    }
    public class SaleRequestDTO { 
        public string ProductName { get; set; } // existing product name
        public int Quantity { get; set; } 
        public decimal Price { get; set; } }

}

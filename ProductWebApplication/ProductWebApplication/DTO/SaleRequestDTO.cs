namespace ProductWebApplication.DTO
{
    public class SaleRequestDTO
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; } // optional if you want to override product price
    }


}

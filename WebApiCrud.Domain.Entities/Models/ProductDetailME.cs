using WebApiCrud.Domain.Entities.Primitives;

namespace WebApiCrud.Domain.Entities.Models
{
    public class ProductDetailME : Entity<int>
    {
        public long ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal? Discount { get; set; }
        public decimal Total { get; set; }  
    }
}
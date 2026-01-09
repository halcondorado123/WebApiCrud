using System.ComponentModel.DataAnnotations;

namespace WebApiCrud.Application.DTO.DTO
{
    public class ProductDetailDTO
    {
        [Required(ErrorMessage = "El código del producto es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "El código del producto debe ser mayor a 0")]
        public long ProductCode { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [StringLength(150, ErrorMessage = "El nombre del producto no puede superar los 150 caracteres")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0, int.MaxValue, ErrorMessage = "La cantidad no puede ser negativa")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El precio no puede ser negativo")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El subtotal no puede ser negativo")]
        public decimal Subtotal { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El impuesto no puede ser negativo")]
        public decimal Tax { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El descuento no puede ser negativo")]
        public decimal? Discount { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "El total no puede ser negativo")]
        public decimal Total { get; set; }
    }
}

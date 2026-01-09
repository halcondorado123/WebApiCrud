using System.ComponentModel.DataAnnotations;

namespace WebApiCrud.Application.DTO.DTO
{
    public class UpdateProductDTO
    {
        [Required(ErrorMessage = "ProductCode es obligatorio")]
        [Range(1, long.MaxValue, ErrorMessage = "ProductCode debe ser positivo")]
        public long ProductCode { get; set; }

        [Required(ErrorMessage = "ProductName es obligatorio")]
        [StringLength(150, MinimumLength = 3, ErrorMessage = "ProductName debe tener entre 3 y 150 caracteres")]
        public string ProductName { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Quantity debe ser mayor a 0")]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Price debe ser mayor a 0")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Discount no puede ser negativo")]
        public decimal Discount { get; set; }
    }
}

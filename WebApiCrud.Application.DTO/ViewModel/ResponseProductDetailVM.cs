using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApiCrud.Application.DTO.ViewModel
{
    public class ResponseProductDetailVM
    {
        public int Id { get; set; } 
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

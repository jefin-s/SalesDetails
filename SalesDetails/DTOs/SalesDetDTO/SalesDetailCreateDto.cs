using System.ComponentModel.DataAnnotations;

namespace SalesDetails.DTOs.SalesDetDTO
{
    public class SalesDetailCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }
}

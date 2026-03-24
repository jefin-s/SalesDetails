using System.ComponentModel.DataAnnotations;

namespace SalesDetails.Models
{
    public class SalesDetail
    {
        public int Id { get; set; }
        public int SalesHeaderId { get; set; }
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }

        public SalesHeader SalesHeader { get; set; }
    }
}

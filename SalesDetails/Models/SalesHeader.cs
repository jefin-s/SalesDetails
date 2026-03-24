using System.ComponentModel.DataAnnotations;

namespace SalesDetails.Models
{
    public class SalesHeader
    {

        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        public string CustomerName { get; set; }

        [Required]
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }

        public List<SalesDetail> SalesDetails { get; set; }
    }
}

using SalesDetails.DTOs.SalesDetDTO;
using System.ComponentModel.DataAnnotations;

namespace SalesDetails.DTOs.SalesHeaderDTO
{
    public class SalesHeaderCreateDto
    {
        [Required]
        [MinLength(3)]
        public string CustomerName { get; set; }
        [Required]
        public DateTime? Date { get; set; }

        public List<SalesDetailCreateDto> SalesDetails { get; set; }
    }
}

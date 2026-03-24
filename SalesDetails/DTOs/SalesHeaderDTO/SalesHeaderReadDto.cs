using SalesDetails.DTOs.SalesDetDTO;

namespace SalesDetails.DTOs.SalesHeaderDTO
{
    public class SalesHeaderReadDto
    {
         public int Id { get; set; }
    public string CustomerName { get; set; }
    public DateTime Date { get; set; }
    public decimal TotalAmount { get; set; }

    public List<SalesDetailReadDto> SalesDetails { get; set; }
    }
}

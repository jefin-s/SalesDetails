using SalesDetails.DTOs.SalesHeaderDTO;

namespace SalesDetails.Services.Interfaces
{
    public interface IItemServices
    {
        Task<IEnumerable<SalesHeaderReadDto>> GetAll();
        Task<SalesHeaderReadDto> GetById(int id);
        Task<SalesHeaderReadDto> Create(SalesHeaderCreateDto dto);
        Task<bool> Delete(int id);
    }
}

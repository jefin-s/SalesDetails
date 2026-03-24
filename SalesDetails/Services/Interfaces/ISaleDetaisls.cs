using SalesDetails.DTOs.SalesDetDTO;

namespace SalesDetails.Services.Interfaces
{
    public interface ISaleDetaisls
    {
        Task<IEnumerable<SalesDetailReadDto>> GetAll();
        Task<SalesDetailReadDto> GetById(int id);
        Task<SalesDetailReadDto> Create(int headerId, SalesDetailCreateDto dto);
        Task<bool> Update(int id, SalesDetailCreateDto dto);
        Task<bool> Delete(int id);
    }
}

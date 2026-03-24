using SalesDetails.DTOs.SalesDetDTO;
using SalesDetails.DTOs.SalesHeaderDTO;
using SalesDetails.Models;
using SalesDetails.Repositories;
using SalesDetails.Repositories.Interfaces;
using SalesDetails.Services.Interfaces;

namespace SalesDetails.Services
{
    public class SalesHeaderServices:IItemServices
    {
        private readonly ISalesHeaderRepsository _repo;

        public SalesHeaderServices(ISalesHeaderRepsository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<SalesHeaderReadDto>> GetAll()
        {
            var data = await _repo.GetAll();

            return data.Select(MapToDto);
        }

        public async Task<SalesHeaderReadDto> GetById(int id)
        {
            var data = await _repo.GetById(id);
            if (data == null) return null;

            return MapToDto(data);
        }

        public async Task<SalesHeaderReadDto> Create(SalesHeaderCreateDto dto)
        {
            var entity = new SalesHeader
            {
                CustomerName = dto.CustomerName,
                Date = dto.Date.Value,
                SalesDetails = dto.SalesDetails.Select(d => new SalesDetail
                {
                    ProductName = d.ProductName,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.Quantity * d.UnitPrice
                }).ToList()
            };

            entity.TotalAmount = entity.SalesDetails.Sum(x => x.LineTotal);

            await _repo.Add(entity);
            await _repo.Save();

            return MapToDto(entity);
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _repo.GetById(id);
            if (data == null) return false;

            await _repo.Delete(data);
            await _repo.Save();

            return true;
        }

       
        private SalesHeaderReadDto MapToDto(SalesHeader s)
        {
            return new SalesHeaderReadDto
            {
                Id = s.Id,
                CustomerName = s.CustomerName,
                Date = s.Date,
                TotalAmount = s.TotalAmount,
                SalesDetails = s.SalesDetails?.Select(d => new SalesDetailReadDto
                {
                    Id = d.Id,
                    ProductName = d.ProductName,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.LineTotal
                }).ToList()
            };
        }
    }
}

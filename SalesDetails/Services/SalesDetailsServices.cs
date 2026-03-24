using SalesDetails.DTOs.SalesDetDTO;
using SalesDetails.Models;
using SalesDetails.Repositories;
using SalesDetails.Repositories.Interfaces;
using SalesDetails.Services.Interfaces;

namespace SalesDetails.Services
{
    public class SalesDetailsServices:ISaleDetaisls
    {
        private readonly ISalesDetailsRepositorycs _detailRepo;
        private readonly ISalesHeaderRepsository _headerRepo;

        public SalesDetailsServices(
            ISalesDetailsRepositorycs detailRepo,
            ISalesHeaderRepsository headerRepo)
        {
            _detailRepo = detailRepo;
            _headerRepo = headerRepo;
        }

        public async Task<IEnumerable<SalesDetailReadDto>> GetAll()
        {
            var data = await _detailRepo.GetAll();
            return data.Select(MapToDto);
        }

        public async Task<SalesDetailReadDto> GetById(int id)
        {
            var data = await _detailRepo.GetById(id);
            if (data == null) return null;

            return MapToDto(data);
        }

        public async Task<SalesDetailReadDto> Create(int headerId, SalesDetailCreateDto dto)
        {
            var header = await _headerRepo.GetById(headerId);
            if (header == null) return null;

            var entity = new SalesDetail
            {
                SalesHeaderId = headerId,
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice,
                LineTotal = dto.Quantity * dto.UnitPrice
            };

            await _detailRepo.Add(entity);
            await _detailRepo.Save();

            await UpdateHeaderTotal(headerId);

            return MapToDto(entity);
        }

        public async Task<bool> Update(int id, SalesDetailCreateDto dto)
        {
            var existing = await _detailRepo.GetById(id);
            if (existing == null) return false;

            existing.ProductName = dto.ProductName;
            existing.Quantity = dto.Quantity;
            existing.UnitPrice = dto.UnitPrice;
            existing.LineTotal = dto.Quantity * dto.UnitPrice;

            await _detailRepo.Update(existing);
            await _detailRepo.Save();

            await UpdateHeaderTotal(existing.SalesHeaderId);

            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _detailRepo.GetById(id);
            if (data == null) return false;

            int headerId = data.SalesHeaderId;

            await _detailRepo.Delete(data);
            await _detailRepo.Save();

            await UpdateHeaderTotal(headerId);

            return true;
        }

   
        private async Task UpdateHeaderTotal(int headerId)
        {
            var header = await _headerRepo.GetById(headerId);

            header.TotalAmount = header.SalesDetails.Sum(x => x.LineTotal);

            await _headerRepo.Update(header);
            await _headerRepo.Save();
        }

        private SalesDetailReadDto MapToDto(SalesDetail d)
        {
            return new SalesDetailReadDto
            {
                Id = d.Id,
                SalesHeaderId = d.SalesHeaderId,
                ProductName = d.ProductName,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                LineTotal = d.LineTotal
            };
        }
    }
}

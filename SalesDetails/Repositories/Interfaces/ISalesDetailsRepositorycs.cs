using SalesDetails.Models;

namespace SalesDetails.Repositories.Interfaces
{
    public interface ISalesDetailsRepositorycs
    {
        Task<List<SalesDetail>> GetAll();
        Task<SalesDetail> GetById(int id);
        Task Add(SalesDetail entity);
        Task Update(SalesDetail entity);
        Task Delete(SalesDetail entity);
        Task Save();
    }
}

using SalesDetails.Models;

namespace SalesDetails.Repositories.Interfaces
{
    public  interface ISalesHeaderRepsository
    {
        Task<List<SalesHeader>> GetAll();
        Task<SalesHeader> GetById(int id);
        Task Add(SalesHeader entity);
        Task Update(SalesHeader entity);
        Task Delete(SalesHeader entity);
        Task Save();
    }
}

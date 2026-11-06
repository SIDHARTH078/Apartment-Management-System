using Apartment_Management_System.Models;
namespace Apartment_Management_System.Data.Service
{
    public interface IResidentsService
    {
        Task<IEnumerable<Resident>> GetAll();
        Task Add(Resident resident);
        Task Update(Resident resident);
        Task Delete(string id);
        IQueryable GetChartData();

    }
}

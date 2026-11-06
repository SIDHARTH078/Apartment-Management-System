using Apartment_Management_System.Models;
using Microsoft.EntityFrameworkCore;
namespace Apartment_Management_System.Data.Service
{
    public class ResidentsService : IResidentsService
    {
        private readonly ApplicationDbContext _context;

        public ResidentsService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task Add(Resident resident)
        {
            _context.Residents.Add(resident);
            await _context.SaveChangesAsync();
        }


        public async Task Update(Resident resident)
        {
            _context.Residents.Update(resident);
            await _context.SaveChangesAsync();
        }
        public async Task Delete(string id)
        {
            var resident = await _context.Residents.FindAsync(id);

            if (resident != null)
            {
                _context.Residents.Remove(resident);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Resident>> GetAll()
        {
            var residents = await _context.Residents.ToListAsync();
            return residents;
        }
        public IQueryable GetChartData()
        {
            var data = _context.Residents
                             .GroupBy(e => e.Resident_Type)
                             .Select(g => new
                             {
                                 Resident_Type  = g.Key,
                                 Total = g.Sum(e => e.Sqft)
                             });
            return data;
        }


    }
}

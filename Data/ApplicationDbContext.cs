using Apartment_Management_System.Models;
using Microsoft.EntityFrameworkCore;
namespace Apartment_Management_System.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

          
        }
        public DbSet<Resident> Residents { get; set; }
    }
}

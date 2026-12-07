using Apartment_Management_System.Models;
using Microsoft.AspNetCore.Identity;

namespace Apartment_Management_System.Data.Service
{
    public interface IAccountService
    {
        Task<IdentityResult> RegisterAsync(ApplicationUser user, string password);

        Task<SignInResult> LoginAsync(string email, string password, bool rememberMe);

        Task LogoutAsync();
        Task AddToRoleAsync(ApplicationUser user, string role);
    }
}
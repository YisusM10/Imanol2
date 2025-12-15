using AdminNoticias.Models;
using AdminNoticias.ViewModels;

namespace AdminNoticias.Services
{
    public interface IAuthService
    {
        Task<User?> ValidateUserAsync(string username, string password);
        Task<bool> ChangePasswordAsync(int userId, string newPassword);
        Task UpdateLastLoginAsync(int userId);
        string HashPassword(string password);
        bool VerifyPassword(string password, string hash);
    }
}

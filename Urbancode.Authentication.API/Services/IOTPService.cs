
namespace Urbancode.Authentication.API.Services
{
    public interface IOTPService
    {
        Task<bool> ValidateOTP(Guid userId, int otp);
        Task<string> CreateOTPSecret(Guid userId);
        Task DeleteOTPSecret(Guid userId);
    }
}
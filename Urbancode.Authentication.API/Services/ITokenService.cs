using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public interface ITokenService
    {
        string GenerateToken(string identity, bool passwordAuthenticated, bool requiresOTP, bool otpAuthenticated, bool passwordResetRequested, long duration = 1);
        Task<bool> ValidateToken(AuthToken token);
        Task BlacklistToken(AuthToken token);
    }
}
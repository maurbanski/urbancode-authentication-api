using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public interface IOTPKeysRepository
    {
        Task CreateEncryptedOTPKey(EncryptedOTPKeyCreateDTO dto);
        Task<EncryptedOTPKey> GetEncryptedOTPKey(Guid userId);
        Task DeleteEncryptedOTPKey(Guid userId);
    }
}
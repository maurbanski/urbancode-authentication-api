
namespace Urbancode.Authentication.API.Repositories
{
    public interface IBlacklistedTokenRepository
    {
        Task<bool> CheckTokenBlacklist(Guid tokenId);
        Task CreateBlacklistedToken(Guid tokenId, DateTime expirationTime);
    }
}
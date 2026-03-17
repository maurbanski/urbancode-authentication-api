
using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public interface ICredentialsService
    {
        Task<Credentials> GetCredentials(string email);
        Task<Credentials> GetCredentials(Guid userId);
        Task<Guid> CreateCredentials(string email, string password);
        Task<bool> ValidateCredentials(string email, string password);
        Task UpdatePassword(Guid userId, string password);
        Task ChangeActivityStatus(Guid userId, bool active);
        Task DeleteCredentials(Guid userId);
    }
}
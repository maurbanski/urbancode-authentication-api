using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public interface ICredentialsRepository
    {
        Task<Guid> CreateCredentials(CredentialsCreateDTO dto);
        Task DeleteCredentials(Guid userId);
        Task<Credentials> GetCredentials(Guid userId);
        Task<Credentials> GetCredentials(string email);
        Task UpdateCredentials(Guid userId, CredentialsUpdateDTO dto);
    }
}
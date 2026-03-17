using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Repositories
{
    public interface IInvitationRepository
    {
        Task<Guid> CreateInvitation(string email);
        Task<Invitation> GetInvitation(Guid invitationId);
        Task UpdateInvitation(Guid invitationId, bool available);
    }
}
using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public interface IInvitationService
    {
        Task<Guid> CreateInvitation(string email);
        Task<Invitation> GetInvitation(Guid invitationId);
        Task RedeemInvitation(Guid invitationId);
    }
}
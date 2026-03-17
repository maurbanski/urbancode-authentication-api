
using Urbancode.Authentication.API.Repositories;
using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public class InvitationService : IInvitationService
    {
        private readonly IInvitationRepository _invitationRepository;

        public InvitationService(IInvitationRepository invitationRepository)
        {
            _invitationRepository = invitationRepository;
        }

        public async Task<Invitation> GetInvitation(Guid invitationId)
        {
            return await _invitationRepository.GetInvitation(invitationId);
        }

        public async Task<Guid> CreateInvitation(string email)
        {
            return await _invitationRepository.CreateInvitation(email);
        }

        public async Task RedeemInvitation(Guid invitationId)
        {
            var invitation = await _invitationRepository.GetInvitation(invitationId);
            if (!invitation.Available) throw new Exception("Invitation no longer available");

            await _invitationRepository.UpdateInvitation(invitationId, false);
        }
    }
}

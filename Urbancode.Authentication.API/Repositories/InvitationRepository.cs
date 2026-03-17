using Dapper;
using System.Data.SqlClient;
using Urbancode.Authentication.API.DBContexts;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public class InvitationRepository : IInvitationRepository
    {
        private readonly IAuthDBContext _authDBContext;

        public InvitationRepository(IAuthDBContext authDBContext)
        {
            _authDBContext = authDBContext;
        }

        public async Task<Invitation> GetInvitation(Guid invitationId)
        {
            var query = "SELECT * FROM invitations WHERE invitation_id = @invitationId";
            var parameters = new
            {
                invitationId,
            };

            using (var connection = _authDBContext.Connection)
            {
                var invitationDBRecord = await connection.QuerySingleAsync<InvitationDTO>(query, parameters);
                return Invitation.FromDTO(invitationDBRecord);
            }
        }

        public async Task<Guid> CreateInvitation(string email)
        {
            var query = "INSERT INTO invitations (recipient_email, available) VALUES (@recipientEmail, @available) RETURNING invitation_id";
            var parameters = new
            {
                recipientEmail = email,
                available = true
            };

            using (var connection = _authDBContext.Connection)
            {
                return await connection.QuerySingleAsync<Guid>(query, parameters);
            }
        }

        public async Task UpdateInvitation(Guid invitationId, bool available)
        {
            var query = "UPDATE invitations SET available = @available WHERE invitation_id = @invitationId";
            var parameters = new
            {
                invitationId,
                available
            };

            using (var connection = _authDBContext.Connection)
            {
                await connection.QueryAsync(query, parameters);
            }
        }

    }
}

using Dapper;
using Urbancode.Authentication.API.DBContexts;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public class OTPKeysRepository : IOTPKeysRepository
    {
        private readonly IAuthDBContext _authDBContext;

        public OTPKeysRepository(IAuthDBContext authDBContext)
        {
            _authDBContext = authDBContext;
        }

        public async Task<EncryptedOTPKey> GetEncryptedOTPKey(Guid userId)
        {
            var query = "SELECT * FROM otp_keys WHERE user_id = @user_id";
            var parameters = new
            {
                user_id = userId
            };

            using (var connection = _authDBContext.Connection)
            {
                var dto = await connection.QuerySingleAsync<EncryptedOTPKeyDTO>(query, parameters);
                return EncryptedOTPKey.FromDTO(dto);
            }
        }

        public async Task CreateEncryptedOTPKey(EncryptedOTPKeyCreateDTO dto)
        {
            var query = "INSERT INTO otp_keys (user_id, key_encrypted, initialisation_vector) VALUES (@user_id, @key_encrypted, @initialisation_vector)";
            var parameters = new
            {
                dto.user_id,
                dto.key_encrypted,
                dto.initialisation_vector
            };

            using (var connection = _authDBContext.Connection)
            {
                await connection.QueryAsync(query, parameters);
            }
        }

        public async Task DeleteEncryptedOTPKey(Guid userId)
        {
            var query = "DELETE FROM otp_keys WHERE user_id = @user_id";
            var parameters = new
            {
                user_id = userId
            };

            using (var connection = _authDBContext.Connection)
            {
                await connection.QueryAsync(query, parameters);
            }
        }
    }
}

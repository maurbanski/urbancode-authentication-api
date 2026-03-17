using Dapper;
using Urbancode.Authentication.API.DBContexts;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public class BlacklistedTokenRepository : IBlacklistedTokenRepository
    {
        private readonly IAuthDBContext _authDBContext;
        public BlacklistedTokenRepository(IAuthDBContext authDBContext)
        {
            _authDBContext = authDBContext;
        }

        public async Task<bool> CheckTokenBlacklist(Guid tokenId)
        {
            var query = "SELECT * FROM token_blacklist WHERE token_id = @token_id";
            var parameters = new
            {
                token_id = tokenId
            };

            using (var connection = _authDBContext.Connection)
            {
                var tokens = await connection.QueryAsync<BlacklistedTokenDTO>(query, parameters);
                return tokens.Any();
            }
        }

        public async Task CreateBlacklistedToken(Guid tokenId, DateTime expirationTime)
        {
            var query = "INSERT INTO token_blacklist (token_id, expiration_time) VALUES (@token_id, @expiration_time)";
            var parameters = new
            {
                token_id = tokenId,
                expiration_time = expirationTime
            };

            using (var connection = _authDBContext.Connection)
            {
                await connection.QueryAsync(query, parameters);
            }
        }
    }
}

using Dapper;
using Urbancode.Authentication.API.DBContexts;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.API.Repositories
{
    public class CredentialsRepository : ICredentialsRepository
    {
        private readonly IAuthDBContext _authDBContext;

        public CredentialsRepository(IAuthDBContext authDBContext)
        {
            _authDBContext = authDBContext;
        }

        public async Task<Credentials> GetCredentials(Guid userId)
        {
            var query = "SELECT * FROM credentials WHERE user_id = @user_id";
            var parameters = new
            {
                user_id = userId
            };

            using (var connection = _authDBContext.Connection)
            {
                var dto = await connection.QuerySingleAsync<CredentialsDTO>(query, parameters);
                return Credentials.FromDTO(dto);
            }
        }

        public async Task<Credentials> GetCredentials(string email)
        {
            var query = "SELECT * FROM credentials WHERE email = @email";
            var parameters = new
            {
                email
            };

            using (var connection = _authDBContext.Connection)
            {
                var dto = await connection.QuerySingleAsync<CredentialsDTO>(query, parameters);
                return Credentials.FromDTO(dto);
            }
        }

        public async Task<Guid> CreateCredentials(CredentialsCreateDTO dto)
        {
            var query = "INSERT INTO credentials (email, password_hash, active) VALUES (@email, @password_hash, @active) RETURNING user_id";
            var parameters = new
            {
                email = dto.email,
                password_hash = dto.password_hash,
                active = dto.active
            };

            using (var connection = _authDBContext.Connection)
            {
                return await connection.QuerySingleAsync<Guid>(query, parameters);
            }
        }

        public async Task UpdateCredentials(Guid userId, CredentialsUpdateDTO dto)
        {
            var query = "UPDATE credentials SET email = @email, password_hash = @password_hash, active = @active WHERE user_id = @user_id";
            var parameters = new
            {
                user_id = userId,
                email = dto.email,
                password_hash = dto.password_hash,
                active = dto.active
            };

            using (var connection = _authDBContext.Connection)
            {
                await connection.QueryAsync(query, parameters);
            }
        }

        public async Task DeleteCredentials(Guid userId)
        {
            var query = "DELETE FROM credentials WHERE user_id = @user_id";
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

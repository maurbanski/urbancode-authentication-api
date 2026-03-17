using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class Credentials
    {
        public Guid UserId { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool Active { get; set; }

        public static Credentials FromDTO(CredentialsDTO dto)
        {
            return new Credentials
            {
                UserId = dto.user_id,
                Email = dto.email,
                PasswordHash = dto.password_hash,
                Active = dto.active
            };
        }

        public CredentialsCreateDTO ToCreateDTO()
        {
            return new CredentialsCreateDTO
            {
                email = this.Email,
                password_hash = this.PasswordHash,
                active = this.Active
            };
        }

        public CredentialsUpdateDTO ToUpdateDTO()
        {
            return new CredentialsUpdateDTO
            {
                email = this.Email,
                password_hash = this.PasswordHash,
                active = this.Active
            };
        }
    }
}

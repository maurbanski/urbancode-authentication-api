using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class EncryptedOTPKey
    {
        public Guid UserId { get; set; }
        public string Hash { get; set; }
        public string InitialisationVector { get; set; }

        public EncryptedOTPKeyDTO ToDTO()
        {
            return new EncryptedOTPKeyDTO
            {
                user_id = UserId,
                key_encrypted = Hash,
                initialisation_vector = InitialisationVector
            };
        }

        public EncryptedOTPKeyCreateDTO ToCreateDTO()
        {
            return new EncryptedOTPKeyCreateDTO
            {
                user_id = UserId,
                key_encrypted = Hash,
                initialisation_vector = InitialisationVector
            };
        }

        public static EncryptedOTPKey FromDTO(EncryptedOTPKeyDTO dto)
        {
            return new EncryptedOTPKey
            {
                UserId = dto.user_id,
                Hash = dto.key_encrypted,
                InitialisationVector = dto.initialisation_vector
            };
        }
    }
}

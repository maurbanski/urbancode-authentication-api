using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.DTOs
{
    public class EncryptedOTPKeyCreateDTO
    {
        public Guid user_id {  get; set; }
        public string key_encrypted { get; set; }
        public string initialisation_vector { get; set; }
    }
}

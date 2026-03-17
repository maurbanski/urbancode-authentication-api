using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.DTOs
{
    public class BlacklistedTokenDTO
    {
        public Guid token_id { get; set; }
        public DateTime expiration_time { get; set; }
    }
}

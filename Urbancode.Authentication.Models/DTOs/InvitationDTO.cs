using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.DTOs
{
    public class InvitationDTO
    {
        public Guid invitation_id { get; set; }
        public string recipient_email { get; set; }
        public bool available { get; set; }
    }
}

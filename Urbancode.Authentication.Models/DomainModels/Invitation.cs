using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Urbancode.Authentication.Models.DTOs;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class Invitation
    {
        public Guid InvitationId { get; set; }
        public string RecipientEmail { get; set; }
        public bool Available { get; set; }

        public static Invitation FromDTO(InvitationDTO dto)
        {
            return new Invitation
            {
                InvitationId = dto.invitation_id,
                RecipientEmail = dto.recipient_email,
                Available = dto.available
            };
        }
    }
}

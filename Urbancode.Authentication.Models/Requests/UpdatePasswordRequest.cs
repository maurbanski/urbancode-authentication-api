using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.Requests
{
    public class UpdatePasswordRequest
    {
        public string Password { get; set; }
        public string PasswordResetToken { get; set; }
    }
}

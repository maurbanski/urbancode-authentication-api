using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class AuthClaims
    {
        public string Identity { get; set; }
        public bool PasswordAuthenticated { get; set; }
        public bool RequiresOTP { get; set; }
        public bool OTPAuthenticated { get; set; }
        public bool PasswordResetRequested { get; set; }
    }
}

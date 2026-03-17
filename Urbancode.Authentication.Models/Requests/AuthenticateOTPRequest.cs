using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.Requests
{
    public class AuthenticateOTPRequest
    {
        public int OTP { get; set; }
        public string Token { get; set; }
    }
}

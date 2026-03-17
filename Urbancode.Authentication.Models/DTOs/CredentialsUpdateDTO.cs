using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Urbancode.Authentication.Models.DTOs
{
    public class CredentialsUpdateDTO
    {
        public string email { get; set; }
        public string password_hash { get; set; }
        public bool active { get; set; }
    }
}

using Newtonsoft.Json;
using Microsoft.IdentityModel.Tokens;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class AuthToken
    {
        public AuthTokenHeader Header { get; set; }
        public AuthTokenPayload Payload { get; set; }
        public string Signature { get; set; }

        public static AuthToken FromStringToken(string stringToken)
        {
            var parts = stringToken.Split(".");
            if (parts.Length != 3) throw new Exception("Input string must be 3 parts separated by '.'");

            var header = JsonConvert.DeserializeObject<AuthTokenHeader>(Base64UrlEncoder.Decode(parts[0]));
            var payload = JsonConvert.DeserializeObject<AuthTokenPayload>(Base64UrlEncoder.Decode(parts[1]));
            var signature = parts[2];

            return new AuthToken
            {
                Header = header,
                Payload = payload,
                Signature = signature
            };
        }
    }
}

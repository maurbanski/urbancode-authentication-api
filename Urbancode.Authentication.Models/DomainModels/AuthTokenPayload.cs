using Newtonsoft.Json;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class AuthTokenPayload
    {
        [JsonProperty(PropertyName = "jti")] public Guid TokenId { get; set; }
        [JsonProperty(PropertyName = "iat")] public long IssuedAt { get; set; }
        [JsonProperty(PropertyName = "exp")] public long ExpirationTime { get; set; }
        public AuthClaims AuthClaims { get; set; }
    }
}

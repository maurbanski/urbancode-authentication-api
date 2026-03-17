using Newtonsoft.Json;

namespace Urbancode.Authentication.Models.DomainModels
{
    public class AuthTokenHeader
    {
        [JsonProperty(PropertyName = "alg")] public string Algorithm { get; set; }
        [JsonProperty(PropertyName = "typ")] public string Type { get; set; }
    }
}

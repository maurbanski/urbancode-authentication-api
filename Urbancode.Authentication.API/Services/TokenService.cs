using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;
using Urbancode.Authentication.API.Repositories;
using Urbancode.Authentication.Models.DomainModels;

namespace Urbancode.Authentication.API.Services
{
    public class TokenService : ITokenService
    {
        private readonly HMACSHA256 _hmac;
        private readonly IBlacklistedTokenRepository _blacklistedTokenRepository;

        public TokenService(IConfiguration configuration, IBlacklistedTokenRepository blacklistedTokenRepository)
        {
            var tokenSigningKeyString = configuration.GetSection("Keys:TokenSecret").Value;
            var tokenSigningKeyBytes = Convert.FromBase64String(tokenSigningKeyString);

            _blacklistedTokenRepository = blacklistedTokenRepository;
            _hmac = new HMACSHA256(tokenSigningKeyBytes);
        }

        public string GenerateToken(string identity, bool passwordAuthenticated, bool requiresOTP, bool otpAuthenticated, bool passwordResetRequested, long duration = 1)
        {
            var header = new AuthTokenHeader
            {
                Algorithm = "SHA256",
                Type = "Signed"
            };

            var payload = new AuthTokenPayload
            {
                TokenId = Guid.NewGuid(),
                IssuedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                ExpirationTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + duration,
                AuthClaims = new AuthClaims
                {
                    Identity = identity,
                    PasswordAuthenticated = passwordAuthenticated,
                    RequiresOTP = requiresOTP,
                    OTPAuthenticated = otpAuthenticated,
                    PasswordResetRequested = passwordResetRequested,
                }
            };

            var headerEncoded = Base64UrlEncoder.Encode(JsonConvert.SerializeObject(header));
            var payloadEncoded = Base64UrlEncoder.Encode(JsonConvert.SerializeObject(payload));

            var signatureEncoded = GenerateTokenSignature(headerEncoded, payloadEncoded);
            return headerEncoded+ "." + payloadEncoded + "." + signatureEncoded;
        }

        public async Task<bool> ValidateToken(AuthToken token)
        {
            var headerString = Base64UrlEncoder.Encode(JsonConvert.SerializeObject(token.Header));
            var payloadString = Base64UrlEncoder.Encode(JsonConvert.SerializeObject(token.Payload));

            var expectedSignature = GenerateTokenSignature(headerString, payloadString);
            if (token.Signature != expectedSignature) return false;
            if (token.Payload.ExpirationTime < DateTimeOffset.UtcNow.ToUnixTimeSeconds()) return false;

            var isTokenBlacklisted = await _blacklistedTokenRepository.CheckTokenBlacklist(token.Payload.TokenId);
            if (isTokenBlacklisted) return false;

            var authClaims = token.Payload.AuthClaims;
            if (authClaims.OTPAuthenticated && !authClaims.PasswordAuthenticated) return false;
            if (authClaims.PasswordResetRequested && (authClaims.OTPAuthenticated || authClaims.PasswordAuthenticated)) return false;
            if (!authClaims.RequiresOTP && authClaims.OTPAuthenticated) return false;

            return true;
        }

        public async Task BlacklistToken(AuthToken token)
        {
            var expirationTime = DateTimeOffset.FromUnixTimeSeconds(token.Payload.ExpirationTime).UtcDateTime;
            await _blacklistedTokenRepository.CreateBlacklistedToken(token.Payload.TokenId, expirationTime);
        }

        private string GenerateTokenSignature(string headerEncoded, string payloadEncoded)
        {
            var signatureInputBytes = Encoding.ASCII.GetBytes(headerEncoded + "." + payloadEncoded);
            var signatureBytes = _hmac.ComputeHash(signatureInputBytes);
            return Base64UrlEncoder.Encode(signatureBytes);
        }

    }
}

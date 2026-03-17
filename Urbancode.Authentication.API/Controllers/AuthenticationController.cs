using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Urbancode.Authentication.API.Services;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.Requests;

namespace Urbancode.Authentication.API.Controllers
{
    [ApiController]
    [Route("auth-requests")]
    public class AuthenticationController : ControllerBase
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly ICredentialsService _credentialsService;
        private readonly IOTPService _otpService;
        private readonly ITokenService _tokenService;

        public AuthenticationController(ILogger<AuthenticationController> logger, ICredentialsService credentialsService, IOTPService otpService, ITokenService tokenService)
        {
            _logger = logger;
            _credentialsService = credentialsService;
            _otpService = otpService;
            _tokenService = tokenService;
        }

        [HttpPost("credentials")]
        public async Task<IActionResult> AuthenticateCredentials([FromBody] AuthenticateCredentialsRequest request)
        {
            try
            {
                var credentialsValid = await _credentialsService.ValidateCredentials(request.Email, request.Password);
                if (!credentialsValid) return BadRequest();

                // Check here if user requires OTP
                var requiresOTP = true;
                long duration = 86400;

                var token = _tokenService.GenerateToken(request.Email, true, requiresOTP, false, false, duration);
                return Ok(token);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        [HttpPost("otp")]
        public async Task<IActionResult> AuthenticateOTP([FromBody] AuthenticateOTPRequest request)
        {
            try
            {
                if (request.Token == null || request.Token.Trim().Length == 0) return BadRequest();
                var authToken = AuthToken.FromStringToken(request.Token);

                var tokenValid = await _tokenService.ValidateToken(authToken);
                if (!tokenValid) return Unauthorized();

                if (!authToken.Payload.AuthClaims.PasswordAuthenticated || !authToken.Payload.AuthClaims.RequiresOTP) return BadRequest();

                var credentials = await _credentialsService.GetCredentials(authToken.Payload.AuthClaims.Identity);
                if (credentials == null) return BadRequest();

                var otpValid = await _otpService.ValidateOTP(credentials.UserId, request.OTP);
                if (!otpValid) return Forbid();

                await _tokenService.BlacklistToken(authToken);
                long duration = 86400;
                var updatedToken = _tokenService.GenerateToken(authToken.Payload.AuthClaims.Identity, true, true, true, false, duration);

                return Ok(updatedToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        [HttpPost("token")]
        public async Task<IActionResult> AuthenticateToken([FromBody] string token)
        {
            try
            {
                if (token == null || token.Trim().Length == 0) return BadRequest();
                var authToken = AuthToken.FromStringToken(token);

                var tokenValid = await _tokenService.ValidateToken(authToken);
                if (!tokenValid) return Unauthorized();

                if (!authToken.Payload.AuthClaims.PasswordAuthenticated || !authToken.Payload.AuthClaims.OTPAuthenticated) return Unauthorized();

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
    }
}

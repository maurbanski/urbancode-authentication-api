using Microsoft.AspNetCore.Mvc;
using Urbancode.Authentication.API.Services;
using Urbancode.Authentication.Models.DomainModels;
using Urbancode.Authentication.Models.Requests;

namespace Urbancode.Authentication.API.Controllers
{
    [ApiController]
    [Route("users")]
    public class UsersController : ControllerBase
    {
        private readonly IInvitationService _invitationService;
        private readonly ICredentialsService _credentialsService;
        private readonly ITokenService _tokenService;
        private readonly IOTPService _otpService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IInvitationService invitationService, ICredentialsService credentialsService, 
            ITokenService tokenService, IOTPService otpService, 
            ILogger<UsersController> logger)
        {
            _credentialsService = credentialsService;
            _invitationService = invitationService;
            _tokenService = tokenService;
            _otpService = otpService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
        {
            try
            {
                var invitation = await _invitationService.GetInvitation(request.InvitationCode);
                if (!invitation.Available) return StatusCode(410, "Invitation unavailable");
                if (invitation.RecipientEmail != request.Email) return BadRequest();

                var userId = await _credentialsService.CreateCredentials(request.Email, request.Password);
                var otpSecret = await _otpService.CreateOTPSecret(userId);
                await _invitationService.RedeemInvitation(invitation.InvitationId);

                return Ok(otpSecret);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        [HttpDelete] // ADMIN
        public async Task<IActionResult> DeleteUser(string email)
        {
            try
            {
                var user = await _credentialsService.GetCredentials(email);
                if (user == null) return NotFound();

                await _otpService.DeleteOTPSecret(user.UserId);
                await _credentialsService.DeleteCredentials(user.UserId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        [HttpPost("password-reset-requests")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdatePasswordRequest request)
        {
            try
            {
                var token = AuthToken.FromStringToken(request.PasswordResetToken);
                var tokenValid = await _tokenService.ValidateToken(token);

                if (!tokenValid) return Unauthorized();

                var credentials = await _credentialsService.GetCredentials(token.Payload.AuthClaims.Identity);
                await _credentialsService.UpdatePassword(credentials.UserId, request.Password);
                await _tokenService.BlacklistToken(token); // Blaclist token following update so it cannot be reused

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

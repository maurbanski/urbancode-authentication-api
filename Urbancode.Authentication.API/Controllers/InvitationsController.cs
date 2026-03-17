using Microsoft.AspNetCore.Mvc;
using Urbancode.Authentication.API.Services;

namespace Urbancode.Authentication.API.Controllers
{
    [ApiController]
    [Route("invitations")]
    public class InvitationsController : ControllerBase
    {
        private readonly IInvitationService _invitationService;
        private readonly ILogger<InvitationsController> _logger;

        public InvitationsController(IInvitationService invitationService, ILogger<InvitationsController> logger)
        {
            _invitationService = invitationService;
            _logger = logger;
        }
 
        [HttpGet]
        public async Task<IActionResult> GetInvitation(Guid invitationCode)
        {
            try
            {
                var invitation = await _invitationService.GetInvitation(invitationCode);
                if (!invitation.Available) return StatusCode(410); // 410 GONE
                return Ok(invitation);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }

        [HttpPost] // ADMIN
        public async Task<IActionResult> CreateInvitation(string email)
        {
            try
            {
                var invitationCode = await _invitationService.CreateInvitation(email);
                return Ok(invitationCode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return BadRequest();
            }
        }
    }
}

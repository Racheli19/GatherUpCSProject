using GatherUp.BL.services;
using GatherUp.core.DO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ParticipantsController : ControllerBase
    {
        private readonly ParticipantManager _participantManager;
        private readonly EventManagerService _eventManagerService;

        public ParticipantsController(ParticipantManager participantManager, EventManagerService eventManagerService)
        {
            _participantManager = participantManager;
            _eventManagerService = eventManagerService;
        }

        [HttpGet("by-event/{eventId}")]
        public IActionResult GetParticipants(int eventId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            var participants = _participantManager.GetParticipantsWithStatus(eventId);
            return Ok(participants);
        }

        [HttpPost("add-to-event/{eventId}")]
        public IActionResult AddParticipant(int eventId, [FromBody] Participant participant)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            _participantManager.AddParticipantToEvent(eventId, participant);
            return Ok();
        }

        [HttpPut("{participantId}/rsvp")]
        public IActionResult ConfirmRsvp(int participantId, [FromBody] RsvpRequest request)
        {
            _participantManager.ConfirmRsvp(participantId, request.IsAttending);
            return NoContent();
        }

        [HttpPut("{participantId}/mailing-preferences")]
        public IActionResult UpdateMailingPreferences(int participantId, [FromBody] MailingPreferences preferences)
        {
            _participantManager.UpdateMailingPreferences(participantId, preferences);
            return NoContent();
        }

        public record RsvpRequest(bool IsAttending);
    }
}

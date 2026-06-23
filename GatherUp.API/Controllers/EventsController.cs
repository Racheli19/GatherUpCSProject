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
    public class EventsController : ControllerBase
    {
        private readonly EventManagerService _eventManagerService;

        public EventsController(EventManagerService eventManagerService)
        {
            _eventManagerService = eventManagerService;
        }

        // כל אחד יכול לראות פרטי אירוע
        [AllowAnonymous]
        [HttpGet("{id}")]
        public IActionResult GetEvent(int id)
        {
            var ev = _eventManagerService.GetEvent(id);
            return Ok(ev);
        }

        // כל אחד יכול לראות אירועים של מנהל
        [AllowAnonymous]
        [HttpGet("by-manager/{managerId}")]
        public IActionResult GetEventsByManager(int managerId)
        {
            var events = _eventManagerService.GetEventsByManager(managerId);
            return Ok(events);
        }

        // אירועים שמשתמש משתתף בהם
        [AllowAnonymous]
        [HttpGet("by-participant/{participantId}")]
        public IActionResult GetEventsByParticipant(int participantId)
        {
            var events = _eventManagerService.GetEventsByParticipant(participantId);
            return Ok(events);
        }

        // יצירת אירוע - כל משתמש מחובר
        [HttpPost]
        public IActionResult CreateEvent([FromBody] Event newEvent)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            newEvent.ManagerId = userId;
            _eventManagerService.CreateEvent(newEvent);
            return CreatedAtAction(nameof(GetEvent), new { id = newEvent.Id }, newEvent);
        }

        // עריכת אירוע - רק המנהל שיצר אותו
        [HttpPut("{id}")]
        public IActionResult UpdateEvent(int id, [FromBody] Event updatedEvent)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = _eventManagerService.GetEvent(id);

            if (existing.ManagerId != userId)
                return Forbid();

            updatedEvent.Id = id;
            _eventManagerService.UpdateEvent(updatedEvent, HttpContext.RequestServices.GetRequiredService<GatherUp.core.Interfaces.IEventNotifier>());
            return NoContent();
        }

        // שליחת הודעה למשתתפים - רק המנהל שלהם
        [HttpPost("{id}/message")]
        public IActionResult SendMessage(int id, [FromBody] MessageRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = _eventManagerService.GetEvent(id);

            if (existing.ManagerId != userId)
                return Forbid();

            _eventManagerService.SendMessageToParticipants(id, request.Subject, request.Body);
            return Ok();
        }

        public record MessageRequest(string Subject, string Body);
    }
}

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
    public class PollsController : ControllerBase
    {
        private readonly PollManager _pollManager;
        private readonly EventManagerService _eventManagerService;

        public PollsController(PollManager pollManager, EventManagerService eventManagerService)
        {
            _pollManager = pollManager;
            _eventManagerService = eventManagerService;
        }

        // יצירת סקר - רק מנהל האירוע
        [HttpPost("create/{eventId}")]
        public IActionResult CreatePoll(int eventId, [FromBody] CreatePollRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            var questions = request.Questions
                .Select(q => (q.QuestionText, q.Options))
                .ToList();

            _pollManager.CreatePoll(request.Name, questions, eventId, request.ClosingDate);
            return Ok();
        }

        // הצבעה בסקר - כל משתמש מחובר
        [HttpPost("{pollId}/vote")]
        public IActionResult SubmitVote(int pollId, [FromBody] VoteRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var voterId = request.ParticipantId ?? userId;
            _pollManager.SubmitVote(pollId, request.QuestionId, voterId, request.Choice);
            return NoContent();
        }

        // תוצאות סקר - כל אחד
        [AllowAnonymous]
        [HttpGet("{pollId}/results")]
        public IActionResult GetResults(int pollId)
        {
            var results = _pollManager.GetPollResults(pollId);
            return Ok(results);
        }

        // מידע בסיסי על סקר כולל תאריך סגירה
        [AllowAnonymous]
        [HttpGet("{pollId}")]
        public IActionResult GetPoll(int pollId)
        {
            var poll = _pollManager.GetPoll(pollId);
            return Ok(new {
                poll.Id,
                poll.Name,
                poll.ClosingDate,
                poll.IsOpen,
                Questions = poll.Questions.Select(q => new { q.Id, q.QuestionText, q.Options })
            });
        }

        // הבחירות של משתמש ספציפי בסקר
        [HttpGet("{pollId}/my-votes")]
        public IActionResult GetMyVotes(int pollId, [FromQuery] int? asParticipant)
        {
            var userId = asParticipant ?? int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            try
            {
                var votes = _pollManager.GetUserVotes(pollId, userId);
                return Ok(votes);
            }
            catch
            {
                return Ok(new Dictionary<int, string?>());
            }
        }

        public record QuestionDto(string QuestionText, List<string> Options);
        public record CreatePollRequest(string Name, DateTime ClosingDate, List<QuestionDto> Questions);
        public record VoteRequest(int QuestionId, string Choice, int? ParticipantId);
    }
}

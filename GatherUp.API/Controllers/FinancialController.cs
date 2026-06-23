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
    public class FinancialController : ControllerBase
    {
        private readonly FinanceManager _financeManager;
        private readonly VendorManager _vendorManager;
        private readonly EventManagerService _eventManagerService;

        public FinancialController(FinanceManager financeManager, VendorManager vendorManager, EventManagerService eventManagerService)
        {
            _financeManager = financeManager;
            _vendorManager = vendorManager;
            _eventManagerService = eventManagerService;
        }

        [HttpGet("summary/{eventId}")]
        public IActionResult GetSummary(int eventId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            var summary = _financeManager.GetFinancialSummary(eventId);
            return Ok(summary);
        }

        [HttpGet("balance/{eventId}")]
        public IActionResult GetBalance(int eventId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            var balance = _financeManager.CalculateCurrentBalance(eventId);
            return Ok(new { balance });
        }

        [HttpPost("payment/{eventId}/{participantId}")]
        public IActionResult RegisterPayment(int eventId, int participantId, [FromBody] PaymentRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            _financeManager.RegisterPayment(participantId, request.Amount);
            return NoContent();
        }

        [HttpPost("reminders/{eventId}")]
        public IActionResult SendReminders(int eventId, [FromBody] ReminderRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            _financeManager.SendPaymentReminders(eventId, request.BankDetails);
            return Ok();
        }

        [HttpPost("vendor/{eventId}")]
        public IActionResult AddVendor(int eventId, [FromBody] VendorAllocation vendor)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            _vendorManager.AddVendorToEvent(eventId, vendor);
            return Ok();
        }

        [HttpPut("vendor/{eventId}/{vendorId}/debt")]
        public IActionResult AddDebt(int eventId, int vendorId, [FromBody] DebtRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            _vendorManager.AddVendorDebt(vendorId, request.Amount);
            return NoContent();
        }

        [HttpGet("vendors/{eventId}")]
        public IActionResult GetVendors(int eventId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ev = _eventManagerService.GetEvent(eventId);

            if (ev.ManagerId != userId)
                return Forbid();

            var vendors = _vendorManager.GetEventVendors(eventId);
            return Ok(vendors);
        }

        public record PaymentRequest(decimal Amount);
        public record ReminderRequest(string BankDetails);
        public record DebtRequest(decimal Amount);
    }
}

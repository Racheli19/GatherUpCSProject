using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PersonController : ControllerBase
    {
        private readonly IRepository<EventManager> _managerRepo;
        private readonly IRepository<EventHost> _hostRepo;
        private readonly IRepository<Participant> _participantRepo;

        public PersonController(
            IRepository<EventManager> managerRepo,
            IRepository<EventHost> hostRepo,
            IRepository<Participant> participantRepo)
        {
            _managerRepo = managerRepo;
            _hostRepo = hostRepo;
            _participantRepo = participantRepo;
        }

        // הרשמה כמנהל חדש - פתוח לכולם
        [AllowAnonymous]
        [HttpPost("manager")]
        public IActionResult RegisterManager([FromBody] EventManager manager)
        {
            _managerRepo.Add(manager);
            return CreatedAtAction(nameof(GetManager), new { id = manager.Id }, manager);
        }

        [AllowAnonymous]
        [HttpGet("manager/{id}")]
        public IActionResult GetManager(int id)
        {
            var manager = _managerRepo.GetById(id);
            return Ok(manager);
        }

        [Authorize(Roles = "Manager")]
        [HttpPut("manager/{id}")]
        public IActionResult UpdateManager(int id, [FromBody] EventManager manager)
        {
            manager.Id = id;
            _managerRepo.Update(manager);
            return NoContent();
        }

        // הרשמה כמארח חדש - פתוח לכולם
        [AllowAnonymous]
        [HttpPost("host")]
        public IActionResult RegisterHost([FromBody] EventHost host)
        {
            _hostRepo.Add(host);
            return CreatedAtAction(nameof(GetHost), new { id = host.Id }, host);
        }

        [AllowAnonymous]
        [HttpGet("host/{id}")]
        public IActionResult GetHost(int id)
        {
            var host = _hostRepo.GetById(id);
            return Ok(host);
        }

        [AllowAnonymous]
        [HttpGet("hosts")]
        public IActionResult GetAllHosts()
        {
            return Ok(_hostRepo.GetAll());
        }

        [HttpPut("host/{id}")]
        public IActionResult UpdateHost(int id, [FromBody] EventHost host)
        {
            host.Id = id;
            _hostRepo.Update(host);
            return NoContent();
        }

        [AllowAnonymous]
        [HttpGet("participant/{id}")]
        public IActionResult GetParticipant(int id)
        {
            var participant = _participantRepo.GetById(id);
            return Ok(participant);
        }

        [HttpPut("participant/{id}")]
        public IActionResult UpdateParticipant(int id, [FromBody] Participant participant)
        {
            participant.Id = id;
            _participantRepo.Update(participant);
            return NoContent();
        }
    }
}

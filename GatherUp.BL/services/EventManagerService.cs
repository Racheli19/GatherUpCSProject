using GatherUp.core.DO;
using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;

namespace GatherUp.BL.services
{
    public class EventManagerService
    {
        private readonly IRepository<Event> _eventRepo;
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<EventManager> _managerRepo;
        private readonly IEmailService _emailService;

        public EventManagerService(
            IRepository<Event> eventRepo,
            IRepository<Participant> participantRepo,
            IRepository<EventManager> managerRepo,
            IEmailService emailService)
        {
            _eventRepo = eventRepo;
            _participantRepo = participantRepo;
            _managerRepo = managerRepo;
            _emailService = emailService;
        }

        public Event GetEvent(int eventId) => _eventRepo.GetById(eventId);

        public void UpdateEvent(Event updatedEvent, IEventNotifier notifier)
        {
            _eventRepo.Update(updatedEvent);
            notifier.RaiseEventDetailsChanged(updatedEvent.Id);
        }

        public void CreateEvent(Event newEvent)
        {
            if (string.IsNullOrWhiteSpace(newEvent.Name))
                throw new ValidationException("Event name is required");
            if (newEvent.ManagerId <= 0)
                throw new ValidationException("ManagerId is required");
            _eventRepo.Add(newEvent);
        }

        public IEnumerable<Event> GetEventsByManager(int managerId) =>
            _eventRepo.GetAll().Where(e => e.ManagerId == managerId);

        public IEnumerable<Event> GetEventsByParticipant(int participantId) =>
            _eventRepo.GetAll().Where(e => e.ParticipantIds.Contains(participantId));

        public void SendMessageToParticipants(int eventId, string subject, string message)
        {
            if (string.IsNullOrWhiteSpace(message)) throw new ValidationException("Message cannot be empty");

            var ev = _eventRepo.GetById(eventId);
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                         && p.MailingPreferences.HasFlag(MailingPreferences.ManagerMessages))
                .ToList()
                .ForEach(p => _emailService.SendEmail(p.Email, subject, message));
        }

        public EventManager GetManager(int managerId) => _managerRepo.GetById(managerId);
    }
}

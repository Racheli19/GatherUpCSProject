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
            IEmailService emailService,
            IEventNotifier notifier)
        {
            _eventRepo = eventRepo;
            _participantRepo = participantRepo;
            _managerRepo = managerRepo;
            _emailService = emailService;

            // המחלקה מאזינה לכל האירועים - כאן נשלחים המיילים
            notifier.OnRsvpConfirmed += OnRsvpConfirmedHandler;
            notifier.OnPaymentMade += OnPaymentMadeHandler;
            notifier.OnPollAnswered += OnPollAnsweredHandler;
            notifier.OnPollCreated += OnPollCreatedHandler;
            notifier.OnEventDetailsChanged += OnEventDetailsChangedHandler;
        }

        // מסך 3b - צפייה בפרטי האירוע
        public Event GetEvent(int eventId) => _eventRepo.GetById(eventId);

        // מסך 3b - עריכת פרטי האירוע + הפעלת event לשליחת מייל למשתתפים
        public void UpdateEvent(Event updatedEvent, IEventNotifier notifier)
        {
            _eventRepo.Update(updatedEvent);
            notifier.RaiseEventDetailsChanged(updatedEvent.Id);
        }

        // מסך 2d - יצירת אירוע חדש
        public void CreateEvent(Event newEvent)
        {
            if (string.IsNullOrWhiteSpace(newEvent.Name))
                throw new ValidationException("Event name is required");
            _eventRepo.Add(newEvent);
        }

        // מסך 2 - כל האירועים של מנהל מסוים
        public IEnumerable<Event> GetEventsByManager(int managerId) =>
            _eventRepo.GetAll().Where(e => e.ManagerId == managerId);

        public IEnumerable<Event> GetEventsByParticipant(int participantId) =>
            _eventRepo.GetAll().Where(e => e.ParticipantIds.Contains(participantId));

        // מסך 3g - שליחת הודעה ישירה מהמנהל למשתתפים שביקשו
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

        // מסך 3 - פרטי המנהל עצמו
        public EventManager GetManager(int managerId) => _managerRepo.GetById(managerId);

        // Handler - נקרא כשמתקבל אישור הגעה (OnRsvpConfirmed)
        private void OnRsvpConfirmedHandler(object sender, int participantId)
        {
            var participant = _participantRepo.GetById(participantId);
            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));
            if (ev == null) return;

            var manager = _managerRepo.GetById(ev.ManagerId);
            if (manager != null)
                _emailService.SendEmail(
                    manager.Email,
                    $"RSVP Confirmed - {ev.Name}",
                    $"{participant.Name} has confirmed attendance.");
        }

        // Handler - נקרא כשמתבצע תשלום (OnPaymentMade)
        private void OnPaymentMadeHandler(object sender, int participantId)
        {
            var participant = _participantRepo.GetById(participantId);
            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));
            if (ev == null) return;

            var manager = _managerRepo.GetById(ev.ManagerId);
            if (manager != null)
                _emailService.SendEmail(
                    manager.Email,
                    $"Payment Received - {ev.Name}",
                    $"{participant.Name} has paid {participant.AmountContributed:C}.");
        }

        // Handler - נקרא כשנוצר סקר (OnPollCreated)
        // שולח מייל לכל משתתף שביקש לדעת על סקרים חדשים
        private void OnPollCreatedHandler(object sender, int pollId)
        {
            _eventRepo.GetAll()
                .Where(ev => ev.PollIds.Any(id => id == pollId))
                .SelectMany(ev => _participantRepo.GetAll()
                    .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                             && p.MailingPreferences.HasFlag(MailingPreferences.newSurveys))
                    .Select(p => new { p.Email, p.Name, EventName = ev.Name }))
                .ToList()
                .ForEach(x => _emailService.SendEmail(
                    x.Email,
                    $"New Poll: {x.EventName}",
                    $"Hi {x.Name}, a new poll has been created for {x.EventName}. Please vote!"));
        }

        // Handler - נקרא כשנענה סקר (OnPollAnswered)
        private void OnPollAnsweredHandler(object sender, int participantId)
        {
            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));
            if (ev == null) return;

            var manager = _managerRepo.GetById(ev.ManagerId);
            if (manager != null)
                _emailService.SendEmail(
                    manager.Email,
                    $"New Poll Response - {ev.Name}",
                    $"A participant has submitted a new poll answer.");
        }

        // Handler - נקרא כשפרטי האירוע משתנים (OnEventDetailsChanged)
        // שולח מייל לכל משתתף שביקש לדעת על שינויים
        private void OnEventDetailsChangedHandler(object sender, int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                         && p.MailingPreferences.HasFlag(MailingPreferences.ChangesEventDetails))
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Event Updated: {ev.Name}",
                    $"Details for {ev.Name} have changed. Date: {ev.Date:d}, Location: {ev.Location}."));
        }
    }
}

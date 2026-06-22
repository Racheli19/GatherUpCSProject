using GatherUp.core.DO;
using GatherUp.core.Interfaces;

namespace GatherUp.BL.services
{
    public class ParticipantManager
    {
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IEmailService _emailService;
        private readonly IEventNotifier _notifier;

        public ParticipantManager(
            IRepository<Participant> participantRepo,
            IRepository<Event> eventRepo,
            IEmailService emailService,
            IEventNotifier notifier)
        {
            _participantRepo = participantRepo;
            _eventRepo = eventRepo;
            _emailService = emailService;
            _notifier = notifier;

            // המחלקה מאזינה ל-OnRsvpConfirmed - כשמישהו מאשר הגעה, שולחים מייל למי שביקש
            _notifier.OnRsvpConfirmed += OnRsvpConfirmedHandler;

            // המחלקה מאזינה ל-OnEventDetailsChanged - כשפרטי האירוע משתנים
            _notifier.OnEventDetailsChanged += OnEventDetailsChangedHandler;
        }

        // הוספת משתתף חדש לאירוע
        // משתמש: מסך 3a - כפתור "הוסף משתתף"
        public void AddParticipantToEvent(int eventId, Participant participant)
        {
            if (string.IsNullOrWhiteSpace(participant.Name))
                throw new ArgumentException("Name is required");
            if (string.IsNullOrWhiteSpace(participant.Email))
                throw new ArgumentException("Email is required");
            //We added validation checks to the BL layer because serialization was inefficient
            //to implement in required.

            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // Any - בדיקה שהמשתתף לא כבר קיים באירוע
            if (ev.ParticipantIds.Any(id => id == participant.Id))
                throw new InvalidOperationException("Participant already in event");

            _participantRepo.Add(participant);
            ev.ParticipantIds.Add(participant.Id);
            _eventRepo.Update(ev);
        }

        // אישור / דחיית הגעה
        // משתמש: מסך 5a - כפתור "אשר הגעה"
        public void ConfirmRsvp(int participantId, bool isAttending)
        {
            var participant = _participantRepo.GetById(participantId);
            if (participant == null) throw new ArgumentException("Participant not found");

            participant.IsAttending = isAttending;
            _participantRepo.Update(participant);

            // מפעילים את ה-event - מי שמאזין (כולל המנהל) יטפל בשליחת המייל
            if (isAttending)
                _notifier.RaiseRsvpConfirmed(participantId);
        }

        // שליחת הזמנות לכל מי שעוד לא ענו
        // משתמש: מסך 3g - כפתור "שלח תזכורת לאשר הגעה"
        public void SendInvitationsToUnanswered(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // LINQ - Where + Any ללא לולאה ידנית
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && p.IsAttending == null)
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Invitation: {ev.Name}",
                    $"Hi {p.Name}, please confirm your attendance for {ev.Name} on {ev.Date:d} at {ev.Location}."));
        }

        // הצגת כל המשתתפים עם הסטטוס שלהם
        // משתמש: מסך 3a - רשימת משתתפים
        public IEnumerable<Participant> GetParticipantsWithStatus(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // LINQ - Where + Any
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id));
        }

        // עדכון העדפות דיוור של משתתף
        // משתמש: מסך 5f - בחירת סוגי הודעות
        public void UpdateMailingPreferences(int participantId, MailingPreferences preferences)
        {
            var participant = _participantRepo.GetById(participantId);
            if (participant == null) throw new ArgumentException("Participant not found");

            participant.MailingPreferences = preferences;
            _participantRepo.Update(participant);
        }

        // שליחת הודעה חופשית מהמנהל לכל המשתתפים
        // משתמש: מסך 3g - כפתור "שלח הודעה מהמנהל"
        public void SendManagerMessage(int eventId, string message)
        {
            if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Message cannot be empty");

            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // LINQ - Where על MailingPreferences.ManagerMessages
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                         && p.MailingPreferences.HasFlag(MailingPreferences.ManagerMessages))
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Message from event manager: {ev.Name}",
                    message));
        }

        // Handler פנימי - נקרא כשמתקבל אישור הגעה
        // שולח מייל למנהל אם הוא ביקש לדעת
        private void OnRsvpConfirmedHandler(int participantId)
        {
            var participant = _participantRepo.GetById(participantId);
            if (participant == null) return;

            // FirstOrDefault - שליפת פרטי המנהל מתוך כל האירועים הרלוונטיים
            var managedEvent = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));

            if (managedEvent == null) return;

            // שולח מייל למנהל האירוע
            var manager = _participantRepo.GetById(managedEvent.ManagerId);
            if (manager != null)
                _emailService.SendEmail(
                    manager.Email,
                    $"RSVP Confirmed - {managedEvent.Name}",
                    $"{participant.Name} has confirmed attendance.");
        }

        // Handler פנימי - נקרא כשפרטי האירוע משתנים
        // שולח מייל לכל מי שביקש לדעת על שינויים
        private void OnEventDetailsChangedHandler(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) return;

            // LINQ - סינון לפי MailingPreferences.ChangesEventDetails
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

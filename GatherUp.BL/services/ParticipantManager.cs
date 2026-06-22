using GatherUp.core.DO;
using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;

namespace GatherUp.BL.services
{
    public class ParticipantManager
    {
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IEventNotifier _notifier;

        public ParticipantManager(
            IRepository<Participant> participantRepo,
            IRepository<Event> eventRepo,
            IEventNotifier notifier)
        {
            _participantRepo = participantRepo;
            _eventRepo = eventRepo;
            _notifier = notifier;
        }

        // מסך 3a - כפתור "הוסף משתתף"
        public void AddParticipantToEvent(int eventId, Participant participant)
        {
            if (string.IsNullOrWhiteSpace(participant.Name))
                throw new ValidationException("Name is required");
            if (string.IsNullOrWhiteSpace(participant.Email))
                throw new ValidationException("Email is required");

            var ev = _eventRepo.GetById(eventId);
            if (ev.ParticipantIds.Any(id => id == participant.Id))
                throw new ValidationException("Participant already in event");

            _participantRepo.Add(participant);
            ev.ParticipantIds.Add(participant.Id);
            _eventRepo.Update(ev);
        }

        // מסך 5a - כפתור "אשר הגעה"
        // מפעיל event - EventManagerService מאזין ושולח מייל למנהל
        public void ConfirmRsvp(int participantId, bool isAttending)
        {
            var participant = _participantRepo.GetById(participantId);
            participant.IsAttending = isAttending;
            _participantRepo.Update(participant);

            if (isAttending)
                _notifier.RaiseRsvpConfirmed(participantId);
        }

        // מסך 3a - רשימת משתתפים
        public IEnumerable<Participant> GetParticipantsWithStatus(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id));
        }

        // מסך 5f - בחירת סוגי הודעות
        public void UpdateMailingPreferences(int participantId, MailingPreferences preferences)
        {
            var participant = _participantRepo.GetById(participantId);
            participant.MailingPreferences = preferences;
            _participantRepo.Update(participant);
        }
    }
}

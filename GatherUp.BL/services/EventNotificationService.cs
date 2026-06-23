using GatherUp.core.DO;
using GatherUp.core.Interfaces;

namespace GatherUp.BL.services
{
    public class EventNotificationService
    {
        private readonly IEmailService _emailService;
        private readonly IRepository<Event> _eventRepo;
        private readonly IRepository<Participant> _participantRepo;

        public EventNotificationService(
            IEmailService emailService,
            IEventNotifier notifier,
            IRepository<Event> eventRepo,
            IRepository<Participant> participantRepo)
        {
            _emailService = emailService;
            _eventRepo = eventRepo;
            _participantRepo = participantRepo;

            notifier.OnRsvpConfirmed += OnRsvpConfirmedHandler;
            notifier.OnPaymentMade += OnPaymentMadeHandler;
            notifier.OnPollAnswered += OnPollAnsweredHandler;
            notifier.OnPollCreated += OnPollCreatedHandler;
            notifier.OnEventDetailsChanged += OnEventDetailsChangedHandler;
            notifier.OnPaymentReminder += OnPaymentReminderHandler;
        }

        private void OnRsvpConfirmedHandler(object sender, EventNotificationData data) =>
            _emailService.SendEmail(
                data.ManagerEmail,
                $"RSVP Confirmed - {data.EventName}",
                $"{data.ParticipantName} has confirmed attendance.");

        private void OnPaymentMadeHandler(object sender, EventNotificationData data) =>
            _emailService.SendEmail(
                data.ManagerEmail,
                $"Payment Received - {data.EventName}",
                $"{data.ParticipantName} has made a payment.");

        private void OnPollCreatedHandler(object sender, int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                         && p.MailingPreferences.HasFlag(MailingPreferences.newSurveys))
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"New Poll: {ev.Name}",
                    $"Hi {p.Name}, a new poll has been created for {ev.Name}. Please vote!"));
        }


        private void OnPollAnsweredHandler(object sender, EventNotificationData data) =>
            _emailService.SendEmail(
                data.ManagerEmail,
                $"New Poll Response - {data.EventName}",
                $"A participant has submitted a new poll answer."); 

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
                    $"Hi {p.Name}, details for {ev.Name} have changed."));
        }

        private void OnPaymentReminderHandler(object sender, (int eventId, string bankDetails) args)
        {
            var ev = _eventRepo.GetById(args.eventId);
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && !p.HasPaid)
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Payment Reminder: {ev.Name}",
                    $"Hi {p.Name}, please transfer {ev.Price} for {ev.Name}.\nBank details: {args.bankDetails}"));
        }
    }
}

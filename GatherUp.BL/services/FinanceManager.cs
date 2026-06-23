using GatherUp.core.DO;
using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;
using GatherUp.BL.Results;

namespace GatherUp.BL.services
{
    public class FinanceManager
    {
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<VendorAllocation> _vendorRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IRepository<EventManager> _managerRepo;
        private readonly IEventNotifier _notifier;
        private readonly IEmailService _emailService;

        public FinanceManager(
            IRepository<Participant> participantRepo,
            IRepository<VendorAllocation> vendorRepo,
            IRepository<Event> eventRepo,
            IRepository<EventManager> managerRepo,
            IEventNotifier notifier,
            IEmailService emailService)
        {
            _participantRepo = participantRepo;
            _vendorRepo = vendorRepo;
            _eventRepo = eventRepo;
            _managerRepo = managerRepo;
            _notifier = notifier;
            _emailService = emailService;
        }

        // מסך 3a / 5b - כפתור "סמן ששולם"
        // מפעיל event - EventManagerService מאזין ושולח מייל למנהל
        public void RegisterPayment(int participantId, decimal amount)
        {
            var participant = _participantRepo.GetById(participantId);
            if (amount <= 0) throw new ValidationException("Amount must be positive");

            participant.HasPaid = true;
            participant.AmountContributed = amount;
            _participantRepo.Update(participant);

            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));
            if (ev == null) return;

            var manager = _managerRepo.GetById(ev.ManagerId);
            var data = new EventNotificationData(ev.Id, ev.Name, participant.Id, participant.Name, participant.Email, manager.Email);
            _notifier.RaisePaymentMade(data);
        }

        // מסך 3g - כפתור "שלח תזכורת לשלם"
        public void SendPaymentReminders(int eventId, string bankDetails)
        {
            if (string.IsNullOrWhiteSpace(bankDetails)) throw new ValidationException("Bank details cannot be empty");

            var ev = _eventRepo.GetById(eventId);
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && !p.HasPaid)
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Payment Reminder: {ev.Name}",
                    $"Hi {p.Name}, please transfer {ev.Price} for {ev.Name}.\nBank details: {bankDetails}"));
        }

        // מסך 3f - תצוגת מצב פיננסי
        public FinancialSummary GetFinancialSummary(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            var paidParticipants = GetPaidParticipants(eventId);
            var totalIncome = paidParticipants.Sum(p => p.AmountContributed);
            var vendors = GetEventVendors(eventId);
            var totalExpenses = vendors.Sum(v => v.AmountOwed);

            return new FinancialSummary(paidParticipants, totalIncome, vendors, totalExpenses, totalIncome - totalExpenses);
        }

        // חישוב תקציב דינמי בשורה אחת - LINQ
        public decimal CalculateCurrentBalance(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && p.IsAttending == true && p.HasPaid)
                .Sum(p => p.AmountContributed)
                - _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id))
                .Sum(v => v.AmountOwed);
        }

        // דוח קבלות - SelectMany
        public IEnumerable<ReceiptSummary> GetReceiptReport(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id))
                .SelectMany(v => v.Receipts)
                .OrderByDescending(r => r.Date)
                .Select(r => new ReceiptSummary(r.Id, r.Amount, r.Date));
        }

        private IEnumerable<Participant> GetPaidParticipants(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && p.HasPaid);
        }

        private IEnumerable<VendorAllocation> GetEventVendors(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id));
        }
    }
}

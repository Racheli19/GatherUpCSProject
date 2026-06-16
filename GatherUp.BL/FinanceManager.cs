using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GatherUp.BL
{
    public record FinancialSummary(
        IEnumerable<Participant> PaidParticipants,
        decimal TotalIncome,
        IEnumerable<VendorAllocation> Vendors,
        decimal TotalExpenses,
        decimal Balance);

    public record ReceiptSummary(int Id, decimal Amount, DateTime Date);

    public class FinanceManager
    {
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<VendorAllocation> _vendorRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IEmailService _emailService;
        private readonly IEventNotifier _notifier;

        public FinanceManager(
            IRepository<Participant> participantRepo,
            IRepository<VendorAllocation> vendorRepo,
            IRepository<Event> eventRepo,
            IEmailService emailService,
            IEventNotifier notifier)
        {
            _participantRepo = participantRepo;
            _vendorRepo = vendorRepo;
            _eventRepo = eventRepo;
            _emailService = emailService;
            _notifier = notifier;

            // מאזינה ל-OnPaymentMade - כשמתבצע תשלום, בודקים אם המנהל ביקש מייל
            _notifier.OnPaymentMade += OnPaymentMadeHandler;
        }

        // רישום תשלום משתתף
        // משתמש: מסך 3a / 5b - כפתור "סמן ששולם"
        public void RegisterPayment(int participantId, decimal amount)
        {
            var participant = _participantRepo.GetById(participantId);
            if (participant == null) throw new ArgumentException("Participant not found");
            if (amount <= 0) throw new ArgumentException("Amount must be positive");

            participant.HasPaid = true;
            participant.AmountContributed = amount;
            _participantRepo.Update(participant);

            // מפעיל event - המנהל יקבל מייל דרך ה-handler במידה וביקש
            _notifier.RaisePaymentMade(participantId);
        }

        // הוספת חוב לספק
        // משתמש: מסך 3f - כפתור "הוסף ספק / עדכן חוב"
        public void AddVendorDebt(int vendorId, decimal amount)
        {
            var vendor = _vendorRepo.GetById(vendorId);
            if (vendor == null) throw new ArgumentException("Vendor not found");
            if (amount <= 0) throw new ArgumentException("Amount must be positive");

            vendor.AmountOwed += amount;
            _vendorRepo.Update(vendor);
        }

        // שליחת תזכורות תשלום לכל מי שלא שילם
        // משתמש: מסך 3g - כפתור "שלח תזכורת לשלם"
        public void SendPaymentReminders(int eventId, string bankDetails)
        {
            if (string.IsNullOrWhiteSpace(bankDetails)) throw new ArgumentException("Bank details cannot be empty");

            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // LINQ - Where + Any ללא לולאה ידנית
            _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && !p.HasPaid)
                .ToList()
                .ForEach(p => _emailService.SendEmail(
                    p.Email,
                    $"Payment Reminder: {ev.Name}",
                    $"Hi {p.Name}, please transfer {ev.Price} for {ev.Name}.\nBank details: {bankDetails}"));
        }

        // סיכום מצב החשבון המלא
        // משתמש: מסך 3f - תצוגת מצב פיננסי
        public FinancialSummary GetFinancialSummary(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            var paidParticipants = GetPaidParticipants(eventId);
            var totalIncome = CalculateTotalIncome(paidParticipants);
            var vendors = GetEventVendors(eventId);
            var totalExpenses = CalculateTotalExpenses(vendors);

            return new FinancialSummary(paidParticipants, totalIncome, vendors, totalExpenses, totalIncome - totalExpenses);
        }

        // חישוב תקציב דינמי בשורה אחת - דרישה a
        // משתמש: מסך 3f - תצוגת יתרה נוכחית
        public decimal CalculateCurrentBalance(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // שרשור LINQ בשורה אחת - סינון + סכימה - הוצאות
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && p.IsAttending == true && p.HasPaid)
                .Sum(p => p.AmountContributed)
                - _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id))
                .Sum(v => v.AmountOwed);
        }

        // דוח קבלות מסודר - דרישה b (SelectMany)
        // משתמש: מסך 3f - רשימת קבלות
        public IEnumerable<ReceiptSummary> GetReceiptReport(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            // SelectMany - שיטוח כל הקבלות מכל הספקים + מיון יורד לפי תאריך
            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id))
                .SelectMany(v => v.Receipts)
                .OrderByDescending(r => r.Date)
                .Select(r => new ReceiptSummary(r.Id, r.Amount, r.Date));
        }

        // בדיקה האם ספק קיים באירוע - דרישה c (Any + FirstOrDefault)
        // משתמש: מסך 3f - לפני הוספת ספק
        public bool VendorExistsInEvent(int eventId, int vendorId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            return ev.SupplierIds.Any(id => id == vendorId);
        }

        // הוספת ספק לאירוע
        // משתמש: מסך 3f - כפתור "הוסף ספק"
        public void AddVendorToEvent(int eventId, VendorAllocation vendor)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            if (ev.SupplierIds.Any(id => id == vendor.Id))
                throw new InvalidOperationException("Vendor already in event");

            _vendorRepo.Add(vendor);
            ev.SupplierIds.Add(vendor.Id);
            _eventRepo.Update(ev);
        }

        // Handler פנימי - נקרא כשמתבצע תשלום
        // שולח מייל למנהל האירוע רק במידה והוא ביקש זאת בהעדפות הדיוור שלו
        private void OnPaymentMadeHandler(int participantId)
        {
            var participant = _participantRepo.GetById(participantId);
            if (participant == null) return;

            // FirstOrDefault - שליפת האירוע הרלוונטי
            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.ParticipantIds.Any(id => id == participantId));
            if (ev == null) return;

            var manager = _participantRepo.GetById(ev.ManagerId);

            // תיקון: בדיקה באמצעות HasFlag שהמנהל אכן ביקש לקבל עדכוני תשלומים
            if (manager != null && manager.MailingPreferences.HasFlag(MailingPreferences.PaymentUpdates))
            {
                _emailService.SendEmail(
                    manager.Email,
                    $"Payment Received - {ev.Name}",
                    $"{participant.Name} has paid {participant.AmountContributed:C} for {ev.Name}.");
            }
        }

        // מתודות פנימיות עזר לסיכום פיננסי
        private IEnumerable<Participant> GetPaidParticipants(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id) && p.HasPaid);
        }

        private decimal CalculateTotalIncome(IEnumerable<Participant> paidParticipants) =>
            paidParticipants.Sum(p => p.AmountContributed);

        private IEnumerable<VendorAllocation> GetEventVendors(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id));
        }

        private decimal CalculateTotalExpenses(IEnumerable<VendorAllocation> vendors) =>
            vendors.Sum(v => v.AmountOwed);
    }
}
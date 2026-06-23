using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using GatherUp.Infrastructure;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Email;
using GatherUp.Infrastructure.Memory;
using GatherUp.Infrastructure.XML;
using GatherUp.BL.services;

namespace GatherUp.Tests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            InitXml("XML/");
        }

        static void InitMemory()
        {
            IRepository<Event> eventRepo = new MemoryRepository<Event>();
            IRepository<VendorAllocation> vendorRepo = new MemoryRepository<VendorAllocation>();
            IRepository<Poll> pollRepo = new MemoryRepository<Poll>();
            IRepository<Participant> participantRepo = new MemoryRepository<Participant>();
            IRepository<ReceiptDetails> receiptRepo = new MemoryRepository<ReceiptDetails>();
            IRepository<EventManager> managerRepo = new MemoryRepository<EventManager>();
            IRepository<EventHost> hostRepo = new MemoryRepository<EventHost>();

            Initialize.Init(eventRepo, vendorRepo, pollRepo, participantRepo, receiptRepo, managerRepo, hostRepo);

            participantRepo.Add(new Participant { Name = "Rina Shapiro", Email = "rina@example.com", IsAttending = true, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ChangesEventDetails });
            participantRepo.Add(new Participant { Name = "Benny Katz", Email = "benny@example.com", IsAttending = null, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ManagerMessages });
            participantRepo.Add(new Participant { Name = "Shira Peretz", Email = "shira@example.com", IsAttending = false, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.newSurveys });

            var fetched = participantRepo.GetById(2);
            Console.WriteLine($"נשלף: {fetched?.Name} | מייל: {fetched?.Email} | שילם: {fetched?.HasPaid}");

            Console.WriteLine("\n--- כל המשתתפים ---");
            foreach (var p in participantRepo.GetAll())
                Console.WriteLine($"Id={p.Id} | {p.Name} | {p.Email} | מגיע: {p.IsAttending?.ToString() ?? "טרם השיב"} | שילם: {p.HasPaid}");
        }

        static void InitXml(string basePath)
        {
            if (Directory.Exists(basePath))
                Directory.Delete(basePath, true);
            Directory.CreateDirectory(basePath);

            IRepository<Event> eventRepo = new XmlRepository<Event>(basePath);
            IRepository<VendorAllocation> vendorRepo = new XmlRepository<VendorAllocation>(basePath);
            IRepository<Poll> pollRepo = new XmlRepository<Poll>(basePath);
            IRepository<Participant> participantRepo = new XmlRepository<Participant>(basePath);
            IRepository<EventManager> managerRepo = new XmlRepository<EventManager>(basePath);
            IRepository<EventHost> hostRepo = new XmlRepository<EventHost>(basePath);
            ReceiptXmlRepository receiptRepo = new ReceiptXmlRepository(basePath);

            Initialize.Init(eventRepo, vendorRepo, pollRepo, participantRepo, receiptRepo, managerRepo, hostRepo);

            EventNotifier notifier = new EventNotifier();
            IEmailService emailService = new EmailService("YOUR_GMAIL@gmail.com", "YOUR_APP_PASSWORD");

            var participantManager = new ParticipantManager(participantRepo, eventRepo, notifier);
            var financeManager = new FinanceManager(participantRepo, vendorRepo, eventRepo, notifier, emailService);
            var vendorManager = new VendorManager(vendorRepo, eventRepo);
            var pollManager = new PollManager(pollRepo, eventRepo, notifier);
            var eventManagerService = new EventManagerService(eventRepo, participantRepo, managerRepo, emailService);
            var eventNotificationService = new EventNotificationService(eventRepo, participantRepo, managerRepo, emailService, notifier);

            // ===== מסך: מנהל האירוע לוחץ על "צור סקר חדש" =====
            Console.WriteLine("\n=== יצירת סקר חדש ===");
            pollManager.CreatePoll(
                "Food Preferences",
                new List<(string, List<string>)>
                {
                    ("What food do you prefer?", new List<string> { "Meat", "Fish", "Vegan" }),
                    ("Any allergies?", new List<string> { "None", "Gluten", "Dairy" })
                },
                eventId: 1,
                closingDate: new DateTime(2026, 8, 1)
            );
            Console.WriteLine("הסקר נוצר בהצלחה!");

            // ===== מסך: משתתף נכנס לסקר ולוחץ על תשובה =====
            Console.WriteLine("\n=== הצבעה בסקר ===");
            var newPoll = pollRepo.GetAll().Last();
            pollManager.SubmitVote(newPoll.Id, 1, participantId: 1, choice: "Meat");
            pollManager.SubmitVote(newPoll.Id, 1, participantId: 2, choice: "Vegan");
            pollManager.SubmitVote(newPoll.Id, 1, participantId: 3, choice: "Meat");
            Console.WriteLine("ההצבעות נרשמו!");

            // ===== מסך: מנהל לוחץ על "ראה תוצאות סקר" =====
            Console.WriteLine("\n=== תוצאות הסקר ===");
            var results = pollManager.GetPollResults(newPoll.Id);
            foreach (var q in results)
            {
                Console.WriteLine($"\nשאלה: {q.QuestionText}");
                foreach (var option in q.Percentages)
                    Console.WriteLine($"  {option.Key}: {option.Value:F1}%");
                Console.WriteLine($"  מנצח: {q.Winner}");
            }

            // ===== מסך: משתתף לוחץ על "אשר הגעה" =====
            Console.WriteLine("\n=== אישור הגעה ===");
            participantManager.ConfirmRsvp(participantId: 2, isAttending: true);
            Console.WriteLine("הגעה אושרה! (מייל נשלח למנהל דרך EventManagerService)");

            // ===== מסך: מנהל לוחץ על "שלח תזכורת לשלם" =====
            Console.WriteLine("\n=== שליחת תזכורות תשלום ===");
            financeManager.SendPaymentReminders(eventId: 1, bankDetails: "Bank Leumi | Account: 12345");

            // ===== מסך: מנהל לוחץ על "סמן ששולם" עבור משתתף =====
            Console.WriteLine("\n=== רישום תשלום ===");
            financeManager.RegisterPayment(participantId: 2, amount: 200);
            Console.WriteLine("התשלום נרשם! (מייל נשלח למנהל דרך EventManagerService)");

            // ===== מסך: מנהל לוחץ על "מצב פיננסי" =====
            Console.WriteLine("\n=== סיכום פיננסי ===");
            var summary = financeManager.GetFinancialSummary(eventId: 1);
            Console.WriteLine($"הכנסות: {summary.TotalIncome:C}");
            Console.WriteLine($"הוצאות: {summary.TotalExpenses:C}");
            Console.WriteLine($"יתרה: {summary.Balance:C}");
        }
    }
}

using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Memory;
using GatherUp.Infrastructure.XML;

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

            Initialize.Init(eventRepo, vendorRepo, pollRepo, participantRepo, receiptRepo);

            participantRepo.Add(new Participant { Id = 10, Name = "Rina Shapiro", Email = "rina@example.com", IsAttending = true, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ChangesEventDetails });
            participantRepo.Add(new Participant { Id = 11, Name = "Benny Katz", Email = "benny@example.com", IsAttending = null, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ManagerMessages });
            participantRepo.Add(new Participant { Id = 12, Name = "Shira Peretz", Email = "shira@example.com", IsAttending = false, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.newSurveys });

            var fetched = participantRepo.GetById(2);
            Console.WriteLine($"נשלף: {fetched?.Name} | מייל: {fetched?.Email} | שילם: {fetched?.HasPaid}");

            Console.WriteLine("\n--- כל המשתתפים ---");
            foreach (var p in participantRepo.GetAll())
                Console.WriteLine($"Id={p.Id} | {p.Name} | {p.Email} | מגיע: {p.IsAttending?.ToString() ?? "טרם השיב"} | שילם: {p.HasPaid}");
        }

        static void InitXml(string basePath)
        {
            Directory.CreateDirectory(basePath);

            IRepository<Event> eventRepo = new XmlRepository<Event>(basePath);
            IRepository<VendorAllocation> vendorRepo = new XmlRepository<VendorAllocation>(basePath);
            IRepository<Poll> pollRepo = new XmlRepository<Poll>(basePath);
            IRepository<Participant> participantRepo = new XmlRepository<Participant>(basePath);
            ReceiptXmlRepository receiptRepo = new ReceiptXmlRepository(basePath);

            Initialize.Init(eventRepo, vendorRepo, pollRepo, participantRepo, receiptRepo);

            participantRepo.Add(new Participant { Id = 10, Name = "Rina Shapiro", Email = "rina@example.com", IsAttending = true, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ChangesEventDetails });
            participantRepo.Add(new Participant { Id = 11, Name = "Benny Katz", Email = "benny@example.com", IsAttending = null, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.ManagerMessages });
            participantRepo.Add(new Participant { Id = 12, Name = "Shira Peretz", Email = "shira@example.com", IsAttending = false, HasPaid = false, AmountContributed = 0, MailingPreferences = MailingPreferences.newSurveys });

            var poll = pollRepo.GetById(1);
            poll.Questions.Add(new PollQuestion<string> { Id = 99, QuestionText = "What food do you prefer?", Options = new List<string> { "Meat", "Fish", "Vegan" }, Votes = new List<PollQuestion<string>.Vote>() });
            pollRepo.Update(poll);

            var existing = poll.Questions[0].Votes.FirstOrDefault(v => v.ParticipantId == 1);
            if (existing != null)
                existing.Choice = poll.Questions[0].Options[1];
            else
                poll.Questions[0].Votes.Add(new PollQuestion<string>.Vote { ParticipantId = 1, Choice = poll.Questions[0].Options[1] });
            pollRepo.Update(poll);

            Console.WriteLine("\n--- כל המשתתפים ---");
            foreach (var p in participantRepo.GetAll())
                Console.WriteLine($"Id={p.Id} | {p.Name} | {p.Email} | מגיע: {p.IsAttending?.ToString() ?? "טרם השיב"} | שילם: {p.HasPaid}");

            receiptRepo.Add(new ReceiptDetails { Id = 1, Amount = 500, Date = DateTime.Now, FilePath = "test_receipt.pdf" });

            try
            {
                receiptRepo.Update(new ReceiptDetails { Id = 1, Amount = 999, Date = DateTime.Now, FilePath = "" });
            }
            catch (NotSupportedException ex)
            {
                Console.WriteLine($"שגיאה צפויה: {ex.Message}");
            }
        }
    }
}

using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Memory;

namespace GatherUp.Tests
{
    internal class Program
    {
        static void Main(string[] args)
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
    }
}

using GatherUp.core.DO;
using GatherUp.core.Interfaces;

namespace GatherUp.Infrastructure.Data
{
    public static class Initialize
    {
        public static void Init(
            IRepository<Event> eventRepo,
            IRepository<VendorAllocation> vendorRepo,
            IRepository<Poll> pollRepo,
            IRepository<Participant> participantRepo,
            IRepository<ReceiptDetails> receiptRepo,
            IRepository<EventManager> managerRepo,
            IRepository<EventHost> hostRepo)
        {
            foreach (var m in ManagerData.Managers)
                managerRepo.Add(m);

            foreach (var h in EventHostData.Hosts)
                hostRepo.Add(h);

            foreach (var ev in EventData.Events)
                eventRepo.Add(ev);

            foreach (var v in VendorData.Vendors)
                vendorRepo.Add(v);

            foreach (var p in PollData.Polls)
                pollRepo.Add(p);

            foreach (var p in ParticipantData.Participants)
                participantRepo.Add(p);
        }
    }
}

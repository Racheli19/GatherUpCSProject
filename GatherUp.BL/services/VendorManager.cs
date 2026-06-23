using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using GatherUp.BL.Results;

namespace GatherUp.BL.services
{
    public class VendorManager
    {
        private readonly IRepository<VendorAllocation> _vendorRepo;
        private readonly IRepository<Event> _eventRepo;

        public VendorManager(IRepository<VendorAllocation> vendorRepo, IRepository<Event> eventRepo)
        {
            _vendorRepo = vendorRepo;
            _eventRepo = eventRepo;
        }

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

        public void AddVendorDebt(int vendorId, decimal amount)
        {
            var vendor = _vendorRepo.GetById(vendorId);
            if (vendor == null) throw new ArgumentException("Vendor not found");
            if (amount <= 0) throw new ArgumentException("Amount must be positive");

            vendor.AmountOwed += amount;
            _vendorRepo.Update(vendor);
        }

        public bool VendorExistsInEvent(int eventId, int vendorId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            return ev.SupplierIds.Any(id => id == vendorId);
        }

        public IEnumerable<VendorAllocation> GetEventVendors(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id));
        }

        public IEnumerable<ReceiptSummary> GetReceiptReport(int eventId)
        {
            var ev = _eventRepo.GetById(eventId);
            if (ev == null) throw new ArgumentException("Event not found");

            return _vendorRepo.GetAll()
                .Where(v => ev.SupplierIds.Any(id => id == v.Id))
                .SelectMany(v => v.Receipts)
                .OrderByDescending(r => r.Date)
                .Select(r => new ReceiptSummary(r.Id, r.Amount, r.Date));
        }
        
    }
}

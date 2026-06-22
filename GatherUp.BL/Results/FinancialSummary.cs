using GatherUp.core.DO;

namespace GatherUp.BL.Results
{
    public record FinancialSummary(
        IEnumerable<Participant> PaidParticipants,
        decimal TotalIncome,
        IEnumerable<VendorAllocation> Vendors,
        decimal TotalExpenses,
        decimal Balance);
}

namespace GatherUp.core.DO
{
    public record PollQuestionResult(
        int QuestionId,
        string QuestionText,
        Dictionary<string, double> Percentages,
        string Winner
    );

    public record ReceiptSummary(int Id, decimal Amount, DateTime Date);

    public record FinancialSummary(
        IEnumerable<Participant> PaidParticipants,
        decimal TotalIncome,
        IEnumerable<VendorAllocation> Vendors,
        decimal TotalExpenses,
        decimal Balance);
}

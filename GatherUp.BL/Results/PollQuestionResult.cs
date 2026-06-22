namespace GatherUp.BL.Results
{
    public record PollQuestionResult(
        int QuestionId,
        string QuestionText,
        Dictionary<string, double> Percentages,
        string Winner
    );
}

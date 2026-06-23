namespace GatherUp.core.DO
{
    public record EventNotificationData(
        int EventId,
        string EventName,
        int ParticipantId,
        string ParticipantName,
        string ParticipantEmail,
        string ManagerEmail);
}

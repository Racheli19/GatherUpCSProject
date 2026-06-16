public interface IEventNotifier
{
    event Action<int> OnRsvpConfirmed;
    event Action<int> OnPaymentMade;
    event Action<int> OnPollAnswered;
    event Action<int> OnPollCreated;
    event Action<int> OnEventDetailsChanged;

    void RaisePollCreated(int pollId);
    void RaisePollAnswered(int participantId);
}
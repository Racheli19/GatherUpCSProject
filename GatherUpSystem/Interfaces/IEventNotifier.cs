namespace GatherUp.core.Interfaces
{
    public interface IEventNotifier
    {
        event Action<int> OnRsvpConfirmed;
        event Action<int> OnPaymentMade;
        event Action<int> OnPollAnswered;
        event Action<int> OnPollCreated;
        event Action<int> OnEventDetailsChanged;

        void RaisePaymentMade(int participantId);
        void RaiseRsvpConfirmed(int participantId);
        void RaisePollCreated(int pollId);
        void RaisePollAnswered(int participantId);
        void RaiseEventDetailsChanged(int eventId);

    }
}
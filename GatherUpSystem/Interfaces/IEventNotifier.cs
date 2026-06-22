namespace GatherUp.core.Interfaces
{
    public interface IEventNotifier
    {
        event EventHandler<int> OnRsvpConfirmed;
        event EventHandler<int> OnPaymentMade;
        event EventHandler<int> OnPollAnswered;
        event EventHandler<int> OnPollCreated;
        event EventHandler<int> OnEventDetailsChanged;

        void RaisePaymentMade(int participantId);
        void RaiseRsvpConfirmed(int participantId);
        void RaisePollCreated(int pollId);
        void RaisePollAnswered(int participantId);
        void RaiseEventDetailsChanged(int eventId);

    }
}
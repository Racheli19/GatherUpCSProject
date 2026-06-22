namespace GatherUp.core.Interfaces
{
    // ממשק מאוחד: מגדיר הן את האירועים והן את מתודות ההפעלה שלהם
    public interface IEventNotifier
    {
        event EventHandler<int> OnRsvpConfirmed;
        event EventHandler<int> OnPaymentMade;
        event EventHandler<int> OnPollAnswered;
        event EventHandler<int> OnPollCreated;
        event EventHandler<int> OnEventDetailsChanged;

        void RaiseRsvpConfirmed(int participantId);
        void RaisePaymentMade(int participantId);
        void RaisePollCreated(int pollId);
        void RaisePollAnswered(int participantId);
        void RaiseEventDetailsChanged(int eventId);
    }
}

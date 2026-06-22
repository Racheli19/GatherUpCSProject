using GatherUp.core.Interfaces;

namespace GatherUp.Infrastructure
{
    public class EventNotifier : IEventNotifier
    {
        public event EventHandler<int> OnRsvpConfirmed;
        public event EventHandler<int> OnPaymentMade;
        public event EventHandler<int> OnPollAnswered;
        public event EventHandler<int> OnPollCreated;
        public event EventHandler<int> OnEventDetailsChanged;

        public void RaiseRsvpConfirmed(int participantId) => OnRsvpConfirmed?.Invoke(this, participantId);
        public void RaisePaymentMade(int participantId) => OnPaymentMade?.Invoke(this, participantId);
        public void RaisePollCreated(int pollId) => OnPollCreated?.Invoke(this, pollId);
        public void RaisePollAnswered(int participantId) => OnPollAnswered?.Invoke(this, participantId);
        public void RaiseEventDetailsChanged(int eventId) => OnEventDetailsChanged?.Invoke(this, eventId);
    }
}

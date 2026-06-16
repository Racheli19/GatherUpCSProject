using GatherUp.core.Interfaces;

namespace GatherUp.Infrastructure
{
    public class EventNotifier : IEventNotifier
    {
        public event Action<int> OnRsvpConfirmed;
        public event Action<int> OnPaymentMade;
        public event Action<int> OnPollAnswered;
        public event Action<int> OnPollCreated;
        public event Action<int> OnEventDetailsChanged;

        public void RaiseRsvpConfirmed(int participantId) => OnRsvpConfirmed?.Invoke(participantId);
        public void RaisePaymentMade(int participantId) => OnPaymentMade?.Invoke(participantId);
        public void RaisePollCreated(int pollId) => OnPollCreated?.Invoke(pollId);
        public void RaisePollAnswered(int participantId) => OnPollAnswered?.Invoke(participantId);
        public void RaiseEventDetailsChanged(int eventId) => OnEventDetailsChanged?.Invoke(eventId);

    }
}

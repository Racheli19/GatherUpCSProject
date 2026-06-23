using GatherUp.core.DO;
using GatherUp.core.Interfaces;

namespace GatherUp.Infrastructure
{
    public class EventNotifier : IEventNotifier
    {
        public event EventHandler<EventNotificationData> OnRsvpConfirmed;
        public event EventHandler<EventNotificationData> OnPaymentMade;
        public event EventHandler<EventNotificationData> OnPollAnswered;
        public event EventHandler<EventNotificationData> OnPollCreated;
        public event EventHandler<int> OnEventDetailsChanged;

        public void RaiseRsvpConfirmed(EventNotificationData data) => OnRsvpConfirmed?.Invoke(this, data);
        public void RaisePaymentMade(EventNotificationData data) => OnPaymentMade?.Invoke(this, data);
        public void RaisePollCreated(EventNotificationData data) => OnPollCreated?.Invoke(this, data);
        public void RaisePollAnswered(EventNotificationData data) => OnPollAnswered?.Invoke(this, data);
        public void RaiseEventDetailsChanged(int eventId) => OnEventDetailsChanged?.Invoke(this, eventId);
    }
}

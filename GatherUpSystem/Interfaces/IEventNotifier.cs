using GatherUp.core.DO;

namespace GatherUp.core.Interfaces
{
    public interface IEventNotifier
    {
        event EventHandler<EventNotificationData> OnRsvpConfirmed;
        event EventHandler<EventNotificationData> OnPaymentMade;
        event EventHandler<EventNotificationData> OnPollAnswered;
        event EventHandler<EventNotificationData> OnPollCreated;
        event EventHandler<int> OnEventDetailsChanged;

        void RaiseRsvpConfirmed(EventNotificationData data);
        void RaisePaymentMade(EventNotificationData data);
        void RaisePollCreated(EventNotificationData data);
        void RaisePollAnswered(EventNotificationData data);
        void RaiseEventDetailsChanged(int eventId);
    }
}

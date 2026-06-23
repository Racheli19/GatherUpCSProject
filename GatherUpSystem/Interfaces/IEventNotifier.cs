using GatherUp.core.DO;

namespace GatherUp.core.Interfaces
{
    public interface IEventNotifier
    {
        event EventHandler<EventNotificationData> OnRsvpConfirmed;
        event EventHandler<EventNotificationData> OnPaymentMade;
        event EventHandler<EventNotificationData> OnPollAnswered;
        event EventHandler<int> OnPollCreated;
        event EventHandler<int> OnEventDetailsChanged;
        event EventHandler<(int eventId, string bankDetails)> OnPaymentReminder;


        void RaiseRsvpConfirmed(EventNotificationData data);
        void RaisePaymentMade(EventNotificationData data);
        void RaisePollCreated(int eventId);
        void RaisePollAnswered(EventNotificationData data);
        void RaiseEventDetailsChanged(int eventId);
        void RaisePaymentReminder(int eventId, string bankDetails);


    }
}

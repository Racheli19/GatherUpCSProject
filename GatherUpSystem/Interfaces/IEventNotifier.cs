namespace GatherUp.core.Interfaces
{
    public interface IEventNotifier
    {
        event Action<int> OnRsvpConfirmed;
        event Action<int> OnPaymentMade;
        event Action<int> OnPollAnswered;
        event Action<int> OnPollCreated;
        event Action<int> OnEventDetailsChanged;
    }
}

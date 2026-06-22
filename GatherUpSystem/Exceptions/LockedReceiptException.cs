namespace GatherUp.core.Exceptions
{
    public class LockedReceiptException : Exception
    {
        public LockedReceiptException()
            : base("Cannot modify or delete a receipt after it has been created.") { }
    }
}

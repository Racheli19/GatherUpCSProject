using System.Diagnostics.CodeAnalysis;

namespace GatherUp.core.DO
{
    public class Participant : Person
    {
        public bool? IsAttending { get; set; }
        public bool HasPaid { get; set; }
        public decimal AmountContributed { get; set; }
        public MailingPreferences MailingPreferences { get; set; }

        [SetsRequiredMembers]

        public Participant() { }
    }
}

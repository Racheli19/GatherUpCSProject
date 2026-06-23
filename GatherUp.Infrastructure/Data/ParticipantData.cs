using GatherUp.core.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Data
{
    public static class ParticipantData
    {
        public static List<Participant> Participants { get; } = new()
        {
            new Participant
            {
                Name = "Maya Cohen",
                Email = "rachelsalikov@gmail.com",
                IsAttending = true,
                HasPaid = true,
                AmountContributed = 150,
                MailingPreferences = MailingPreferences.ChangesEventDetails |
                 MailingPreferences.ManagerMessages |
                    MailingPreferences.newSurveys
            },

            new Participant
            {
                Name = "Shira Levi",
                Email = "tzipi9313@gmail.com",
                IsAttending = false,
                HasPaid = false,
                AmountContributed = 0,
                MailingPreferences = MailingPreferences.ChangesEventDetails

            },

            new Participant
            {
                Name = "Tamar Mizrahi",
                Email = "birthday40mami@gmail.com",
                IsAttending = null,
                HasPaid = false,
                AmountContributed = 50,
                MailingPreferences = MailingPreferences.ChangesEventDetails |
                    MailingPreferences.ManagerMessages
            },
            new Participant
            {
                Name = "Noa Ben David",
                Email = "leasalikov@gmail.com",
                IsAttending = true,
                HasPaid = true,
                AmountContributed = 150,
                MailingPreferences = MailingPreferences.ChangesEventDetails |
                    MailingPreferences.newSurveys
            }
        };
    }
}

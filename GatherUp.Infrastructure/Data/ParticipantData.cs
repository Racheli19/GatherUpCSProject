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
                Id = 1,
                Name = "Moshe Cohen",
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
                Id = 2,
                Name = "David Levi",
                Email = "tzipi9313@gmail.com",
                IsAttending = false,
                HasPaid = false,
                AmountContributed = 0,
                MailingPreferences = MailingPreferences.ChangesEventDetails

            },

            new Participant
            {
                Id = 3,
                Name = "Yaakov Mizrahi",
                Email = "birthday40mami@gmail.com",
                IsAttending = null,
                HasPaid = false,
                AmountContributed = 50,
                MailingPreferences = MailingPreferences.ChangesEventDetails |
                    MailingPreferences.ManagerMessages
            }
        };
    }
}

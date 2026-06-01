using GatherUp.core.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Data
{
    public static class EventData
    {
        public static List<Event> Events { get; } = new()
        {
            new Event
            {
                Id = 1,
                Name = "End Of Year Party",
                Date = new DateTime(2026, 7, 15),
                Location = "Tel Aviv",
                Price = 200,

                ParticipantIds = new List<int>
                {
                    1,
                    2,
                    3
                },

                ManagerId = 1,
                HostId = 2,

                SupplierIds = new List<int>
                {
                    1
                },

                PollIds = new List<int>
                {
                    1,
                    2
                }
            }
        };
    }
}



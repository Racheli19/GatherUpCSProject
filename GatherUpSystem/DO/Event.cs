using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.core.DO
{
    public class Event:IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public decimal Price { get; set; }
        public List<int> ParticipantIds { get; set; }

        public int ManagerId { get; set; }
        public int HostId { get; set; }
        public List<int> SupplierIds { get; set; }
        public List<int> PollIds { get; set; }


    }
}

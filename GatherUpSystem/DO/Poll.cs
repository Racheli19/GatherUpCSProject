using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization; 

namespace GatherUp.core.DO
{
    public class Poll : IEntity
    {
        [XmlAttribute("id")]
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public DateTime ClosingDate { get; set; }

        public bool IsOpen => DateTime.Now < ClosingDate;

        public List<PollQuestion<string>> Questions { get; set; }

        public Poll()
        {
            Questions = new List<PollQuestion<string>>();
        }
    }
}
using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.core.DO
{
    public class PollQuestion<T> : IEntity
    {
        public class Vote
        {
            public int ParticipantId { get; set; }
            public T Choice { get; set; }
            public Vote() { }
        }

        [XmlAttribute("id")]
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public List<T> Options { get; set; }
        public List<Vote> Votes { get; set; }

        public PollQuestion()
        {
            Options = new List<T>();
            Votes = new List<Vote>();
        }
    }
}

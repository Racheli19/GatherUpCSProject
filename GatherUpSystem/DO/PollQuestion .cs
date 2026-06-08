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
        [XmlAttribute("id")]
        public int Id { get; set; }
        public string QuestionText { get; set; }
        [XmlIgnore]
        public List<T> Options { get; set; }
        public Dictionary<int, T> Votes { get; set; }
        public PollQuestion()
        {
            Options = new List<T>();
            Votes = new Dictionary<int, T>();
        }
    }
}

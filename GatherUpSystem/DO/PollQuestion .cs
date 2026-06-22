using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using System.Diagnostics.CodeAnalysis;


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
        //We added the contained class vote to the PollQuestion class because when we used
        //a dictionary data structure to contain the votes, we encountered a problem using
        //xml because xml cannot store dictionary data structure, so we added the contained
        //class and converted the dictionary vote to a list of the vote class type that we
        //created.

        [XmlAttribute("id")]
        public int Id { get; set; }
        public required string QuestionText { get; set; }
        public List<T> Options { get; set; }
        public List<Vote> Votes { get; set; }

        [SetsRequiredMembers]
        public PollQuestion()
        {
            QuestionText = string.Empty;
            Options = new List<T>();
            Votes = new List<Vote>();
        }
    }
}
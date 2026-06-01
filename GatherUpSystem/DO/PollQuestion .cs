using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.core.DO
{
    public class PollQuestion<T> : IEntity
    {
        public int Id { get; set; }
        public string QuestionText { get; set; }
        public List<T> Options { get; init; }
        public Dictionary<int, T> Votes { get; set; }
    }
}

using GatherUp.core.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Data
{
        public static class PollData
        {
            public static List<Poll> Polls { get; } = new()
        {
            new Poll
            {
                Id = 1,
                Name = "Initial Event Poll",
                Description = "Collecting initial preferences for the event",
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        Id = 1,
                        QuestionText = "What date do you prefer for the event?",
                        Options = new List<string>
                        {
                            "2026-07-10",
                            "2026-07-15",
                            "2026-07-20"
                        },
                        Votes = new Dictionary<int, string>
                        {
                            { 1, "2026-07-15" },
                            { 2, "2026-07-15" },
                            { 3, "2026-07-20" }
                        }
                    },

                    new PollQuestion<string>
                    {
                        Id = 2,
                        QuestionText = "Preferred location?",
                        Options = new List<string>
                        {
                            "Tel Aviv",
                            "Jerusalem",
                            "Haifa"
                        },
                        Votes = new Dictionary<int, string>
                        {
                            { 1, "Tel Aviv" },
                            { 2, "Haifa" }
                        }
                    }
                }
            },

            new Poll
            {
                Id = 2,
                Name = "Post Event Feedback",
                Description = "Feedback after the event",
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        Id = 1,
                        QuestionText = "How satisfied are you?",
                        Options = new List<string>
                        {
                            "Very satisfied",
                            "Satisfied",
                            "Neutral",
                            "Dissatisfied"
                        },
                        Votes = new Dictionary<int, string>
                        {
                            { 1, "Very satisfied" },
                            { 2, "Satisfied" }
                        }
                    },

                    new PollQuestion<string>
                    {
                        Id = 2,
                        QuestionText = "Would you attend again?",
                        Options = new List<string>
                        {
                            "Yes",
                            "No"
                        },
                        Votes = new Dictionary<int, string>
                        {
                            { 1, "Yes" }
                        }
                    }
                }
            }
        };
        }
    }


using GatherUp.core.DO;
using System.Collections.Generic;

namespace GatherUp.Infrastructure.Data
{
    public static class PollData
    {
        public static List<Poll> Polls { get; } = new()
        {
            new Poll
            {
                Name = "Initial Event Poll",
                Description = "Collecting initial preferences for the event",
                ClosingDate = new DateTime(2026, 7, 1),
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        QuestionText = "What date do you prefer for the event?",
                        Options = new List<string> { "2026-07-10", "2026-07-15", "2026-07-20" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "2026-07-15" },
                            new PollQuestion<string>.Vote { ParticipantId = 2, Choice = "2026-07-15" },
                            new PollQuestion<string>.Vote { ParticipantId = 3, Choice = "2026-07-20" }
                        }
                    },
                    new PollQuestion<string>
                    {
                        QuestionText = "Preferred location?",
                        Options = new List<string> { "Tel Aviv", "Jerusalem", "Haifa" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "Tel Aviv" },
                            new PollQuestion<string>.Vote { ParticipantId = 2, Choice = "Haifa" }
                        }
                    }
                }
            },
            new Poll
            {
                Name = "Post Event Feedback",
                Description = "Feedback after the event",
                ClosingDate = new DateTime(2026, 8, 1),
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        QuestionText = "How satisfied are you?",
                        Options = new List<string> { "Very satisfied", "Satisfied", "Neutral", "Dissatisfied" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "Very satisfied" },
                            new PollQuestion<string>.Vote { ParticipantId = 2, Choice = "Satisfied" }
                        }
                    },
                    new PollQuestion<string>
                    {
                        QuestionText = "Would you attend again?",
                        Options = new List<string> { "Yes", "No" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "Yes" }
                        }
                    }
                }
            },
            new Poll
            {
                Name = "Summer Gathering Preferences",
                Description = "Preferences for the summer gathering",
                ClosingDate = new DateTime(2026, 8, 1),
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        QuestionText = "What activity do you prefer?",
                        Options = new List<string> { "Hiking", "Beach", "City Tour" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "Beach" },
                            new PollQuestion<string>.Vote { ParticipantId = 4, Choice = "Hiking" }
                        }
                    }
                }
            }
        };
    }
}
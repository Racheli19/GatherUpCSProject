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
                Id = 1,
                Name = "Initial Event Poll",
                Description = "Collecting initial preferences for the event",
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        Id = 1,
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
                        Id = 2,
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
                Id = 2,
                Name = "Post Event Feedback",
                Description = "Feedback after the event",
                Questions = new List<PollQuestion<string>>
                {
                    new PollQuestion<string>
                    {
                        Id = 1,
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
                        Id = 2,
                        QuestionText = "Would you attend again?",
                        Options = new List<string> { "Yes", "No" },
                        Votes = new List<PollQuestion<string>.Vote>
                        {
                            new PollQuestion<string>.Vote { ParticipantId = 1, Choice = "Yes" }
                        }
                    }
                }
            }
        };
    }
}

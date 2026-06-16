using GatherUp.core.DO;
using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;


namespace GatherUp.BL.services
{
    public class PollManager
    {
        private readonly IRepository<Poll> _pollRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IEventNotifier _notifier;

        public PollManager(IRepository<Poll> pollRepo, IRepository<Event> eventRepo, IEventNotifier notifier)
        {
            _pollRepo = pollRepo;
            _eventRepo = eventRepo;
            _notifier = notifier;
        }

        public void CreatePoll(string name, List<(string questionText, List<string> options)> questions, int eventId)
        {
            var all = _pollRepo.GetAll();
            var poll = new Poll
            {
                Id = all.Any() ? all.Max(p => p.Id) + 1 : 1,
                Name = name,
                Questions = questions.Select((q, i) => new PollQuestion<string>
                {
                    Id = i + 1,
                    QuestionText = q.questionText,
                    Options = q.options,
                    Votes = new List<PollQuestion<string>.Vote>()
                }).ToList()
            };

            _pollRepo.Add(poll);

            var ev = _eventRepo.GetById(eventId);
            ev.PollIds.Add(poll.Id);
            _eventRepo.Update(ev);

            _notifier.RaisePollCreated(poll.Id);
        }

        public void SubmitVote(int pollId, int questionId, int participantId, string choice)
        {
            var poll = _pollRepo.GetById(pollId);
            var question = poll.Questions.FirstOrDefault(q => q.Id == questionId);

            var existingVote = question.Votes.FirstOrDefault(v => v.ParticipantId == participantId);
            if (existingVote != null)
                question.Votes.Remove(existingVote);

            question.Votes.Add(new PollQuestion<string>.Vote { ParticipantId = participantId, Choice = choice });

            _pollRepo.Update(poll);

            _notifier.RaisePollAnswered(participantId);
        }


        // PollQuestionResult is a result object used by the BL layer.
        // It was created to return poll analysis data (percentages and winning option)
        // in a clear and structured format.
        // Since it is not a core domain entity stored in the system, but rather a
        // calculated result produced by the business logic, it belongs in the BL layer
        // and not in the Core layer.
        public List<PollQuestionResult> GetPollResults(int pollId)
        {
            var poll = _pollRepo.GetById(pollId);

            return poll.Questions.Select(q =>
            {
                var percentages = q.Options.ToDictionary(
                    option => option,
                    option => q.Votes.Count == 0 ? 0.0 :
                        (double)q.Votes.Count(v => v.Choice == option) / q.Votes.Count * 100
                );

                var winner = q.Votes.Count == 0 ? "אין הצבעות" :
                    percentages.MaxBy(x => x.Value).Key;

                return new PollQuestionResult(q.Id, q.QuestionText, percentages, winner);
            }).ToList();
        }



    }

}

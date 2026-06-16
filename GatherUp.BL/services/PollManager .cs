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

        public Dictionary<int, Dictionary<string, double>> GetPollResults(int pollId)
        {
            var poll = _pollRepo.GetById(pollId);

            return poll.Questions.ToDictionary(
                q => q.Id,
                q => q.Options.ToDictionary(
                    option => option,
                    option => q.Votes.Count == 0 ? 0.0 :
                        (double)q.Votes.Count(v => v.Choice == option) / q.Votes.Count * 100
                )
            );
        }


    }

}

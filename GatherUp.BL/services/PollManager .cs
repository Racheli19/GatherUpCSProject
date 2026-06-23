using GatherUp.core.DO;
using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;
using GatherUp.BL.Results;

namespace GatherUp.BL.services
{
    public class PollManager
    {
        private readonly IRepository<Poll> _pollRepo;
        private readonly IRepository<Event> _eventRepo;
        private readonly IRepository<Participant> _participantRepo;
        private readonly IRepository<EventManager> _managerRepo;
        private readonly IEventNotifier _notifier;

        public PollManager(
            IRepository<Poll> pollRepo,
            IRepository<Event> eventRepo,
            IRepository<Participant> participantRepo,
            IRepository<EventManager> managerRepo,
            IEventNotifier notifier)
        {
            _pollRepo = pollRepo;
            _eventRepo = eventRepo;
            _participantRepo = participantRepo;
            _managerRepo = managerRepo;
            _notifier = notifier;
        }

        public void CreatePoll(string name, List<(string questionText, List<string> options)> questions, int eventId, DateTime closingDate)
        {
            var poll = new Poll
            {
                Name = name,
                ClosingDate = closingDate,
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

            var manager = _managerRepo.GetById(ev.ManagerId);
            var participants = _participantRepo.GetAll()
                .Where(p => ev.ParticipantIds.Any(id => id == p.Id)
                         && p.MailingPreferences.HasFlag(MailingPreferences.newSurveys));

            foreach (var participant in participants)
            {
                var data = new EventNotificationData(ev.Id, ev.Name, participant.Id, participant.Name, participant.Email, manager.Email);
                _notifier.RaisePollCreated(data);
            }
        }

        public void SubmitVote(int pollId, int questionId, int participantId, string choice)
        {
            var poll = _pollRepo.GetById(pollId);
            if (!poll.IsOpen) throw new ValidationException("Poll is closed");

            var question = poll.Questions.FirstOrDefault(q => q.Id == questionId);
            if (question == null) throw new NotFoundException("PollQuestion", questionId);

            var existingVote = question.Votes.FirstOrDefault(v => v.ParticipantId == participantId);
            if (existingVote != null)
                question.Votes.Remove(existingVote);

            question.Votes.Add(new PollQuestion<string>.Vote { ParticipantId = participantId, Choice = choice });
            _pollRepo.Update(poll);

            var ev = _eventRepo.GetAll()
                .FirstOrDefault(e => e.PollIds.Any(id => id == pollId));
            if (ev == null) return;

            var participant = _participantRepo.GetById(participantId);
            var manager = _managerRepo.GetById(ev.ManagerId);
            var data = new EventNotificationData(ev.Id, ev.Name, participant.Id, participant.Name, participant.Email, manager.Email);
            _notifier.RaisePollAnswered(data);
        }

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
                var winner = q.Votes.Count == 0 ? "אין הצבעות" : percentages.MaxBy(x => x.Value).Key;
                return new PollQuestionResult(q.Id, q.QuestionText, percentages, winner);
            }).ToList();
        }

        public Poll GetPoll(int pollId) => _pollRepo.GetById(pollId);

        // מחזיר את הבחירה של משתמש ספציפי לכל שאלה
        public Dictionary<int, string?> GetUserVotes(int pollId, int userId)
        {
            var poll = _pollRepo.GetById(pollId);
            return poll.Questions.ToDictionary(
                q => q.Id,
                q => q.Votes.FirstOrDefault(v => v.ParticipantId == userId)?.Choice
            );
        }
    }
}

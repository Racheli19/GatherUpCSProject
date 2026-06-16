using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.BL;

public record PollQuestionResult(
    int QuestionId,
    string QuestionText,
    Dictionary<string, double> Percentages,
    string Winner
);


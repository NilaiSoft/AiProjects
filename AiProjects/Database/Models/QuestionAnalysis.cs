using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects.Database.Models
{

    public class QuestionAnalysis
    {
        public bool IsImperfect { get; set; }

        public string ClarificationQuestion { get; set; }

        public string RefinedQuestion { get; set; }
        public string ChatTitle { get; set; }
    }

}

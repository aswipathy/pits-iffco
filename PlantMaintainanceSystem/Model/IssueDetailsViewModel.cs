using System.Collections.Generic;

namespace TestApplication.Model
{
    public class IssueDetailsViewModel
    {
        public IssueDetailsViewModel()
        {
            Histories = new List<IssueHistory>();
        }

        public Issue Issue { get; set; }
        public IEnumerable<IssueHistory> Histories { get; set; }
    }
}

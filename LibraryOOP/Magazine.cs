using System;

namespace LibraryOOP
{
    public class Magazine : LibraryItem
    {
        private int _issueNumber;

        public int IssueNumber
        {
            get { return _issueNumber; }
            set
            {
                if (!Validator.IsPositive(value))
                {
                    throw new ArgumentException("Issue number must be positive.");
                }
                _issueNumber = value;
            }
        }

        public Magazine(string title, int issueNumber)
            : base(title)
        {
            IssueNumber = issueNumber;
        }

        public override void PrintInfo()
        {
            Console.WriteLine(string.Format("[Magazine] {0} - {1} (Issue {2}) - Available: {3}",
                Id, Title, IssueNumber, IsAvailable));
        }
    }
}

using System;

namespace LibraryOOP
{
    public class DVD : LibraryItem
    {
        private int _durationMinutes;

        public int DurationMinutes
        {
            get { return _durationMinutes; }
            set
            {
                if (!Validator.IsPositive(value))
                {
                    throw new ArgumentException("Duration must be positive.");
                }
                _durationMinutes = value;
            }
        }

        public DVD(string title, int durationMinutes)
            : base(title)
        {
            DurationMinutes = durationMinutes;
        }

        public override void PrintInfo()
        {
            Console.WriteLine(string.Format("[DVD] {0} - {1} ({2} min) - Available: {3}",
                Id, Title, DurationMinutes, IsAvailable));
        }
    }
}

using System;

namespace LibraryOOP
{
    // بيانات الحدث عند تغيّر التوفر
    public class AvailabilityChangedEventArgs : EventArgs
    {
        public Guid ItemId { get; private set; }
        public string Title { get; private set; }
        public bool IsAvailable { get; private set; }
        public string Borrower { get; private set; }

        public AvailabilityChangedEventArgs(Guid id, string title, bool isAvailable, string borrower)
        {
            ItemId = id;
            Title = title;
            IsAvailable = isAvailable;
            Borrower = borrower;
        }
    }
}

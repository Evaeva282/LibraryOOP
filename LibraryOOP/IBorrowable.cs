using System;

namespace LibraryOOP
{
    // واجهة تحدد سلوك قابل للإعارة
    public interface IBorrowable
    {
        bool IsAvailable { get; }
        void Borrow(string borrower);
        void Return();
    }
}

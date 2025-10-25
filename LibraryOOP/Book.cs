using System;

namespace LibraryOOP
{
    public class Book : LibraryItem
    {
        private string _author;
        private int _pages;

        public string Author
        {
            get { return _author; }
            set
            {
                if (!Validator.IsNonEmpty(value))
                {
                    throw new ArgumentException("Author name cannot be empty.");
                }
                _author = value;
            }
        }

        public int Pages
        {
            get { return _pages; }
            set
            {
                if (!Validator.IsPositive(value))
                {
                    throw new ArgumentException("Page count must be positive.");
                }
                _pages = value;
            }
        }

        public Book(string title, string author, int pages)
            : base(title)
        {
            Author = author;
            Pages = pages;
        }

        public override void PrintInfo()
        {
            Console.WriteLine(string.Format("[Book] {0} - {1} by {2} ({3} pages) - Available: {4}",
                Id, Title, Author, Pages, IsAvailable));
        }

        // Example of overriding to change borrow behavior
        public override void Borrow(string borrower)
        {
            base.Borrow(borrower);
            Console.WriteLine(string.Format("The book '{0}' has been borrowed by: {1}", Title, borrower));
        }
    }
}

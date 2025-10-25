using System;

namespace LibraryOOP
{
    // Abstract class representing a general library item that implements IBorrowable
    public abstract class LibraryItem : IBorrowable
    {
        // Encapsulation: private fields
        private readonly Guid _id;
        private string _title;
        private bool _isAvailable;

        // Read-only property for unique ID
        public Guid Id
        {
            get { return _id; }
        }

        // Title property with validation
        public string Title
        {
            get { return _title; }
            set
            {
                if (!Validator.IsNonEmpty(value))
                {
                    throw new ArgumentException("Title cannot be empty.");
                }
                _title = value;
            }
        }

        // Read-only property for availability
        public bool IsAvailable
        {
            get { return _isAvailable; }
        }

        // Delegate and event to notify when availability changes
        public delegate void AvailabilityChangedHandler(object sender, AvailabilityChangedEventArgs e);
        public event AvailabilityChangedHandler AvailabilityChanged;

        // Constructor
        protected LibraryItem(string title)
        {
            _id = Guid.NewGuid();
            Title = title;
            _isAvailable = true;

            // Update total item counter via static property
            LibraryCatalog.TotalItems = LibraryCatalog.TotalItems + 1;
        }

        // Abstract method must be overridden in derived classes
        public abstract void PrintInfo();

        // Implementation of IBorrowable interface
        public virtual void Borrow(string borrower)
        {
            if (!_isAvailable)
            {
                throw new InvalidOperationException("Item is not available for borrowing.");
            }

            _isAvailable = false;
            OnAvailabilityChanged(new AvailabilityChangedEventArgs(Id, Title, false, borrower));
        }

        public virtual void Return()
        {
            if (_isAvailable)
            {
                throw new InvalidOperationException("Item is already available.");
            }

            _isAvailable = true;
            OnAvailabilityChanged(new AvailabilityChangedEventArgs(Id, Title, true, null));
        }

        protected virtual void OnAvailabilityChanged(AvailabilityChangedEventArgs e)
        {
            AvailabilityChangedHandler handler = AvailabilityChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }
    }
}

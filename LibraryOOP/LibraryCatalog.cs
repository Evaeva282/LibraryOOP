using System;
using System.Collections.Generic;

namespace LibraryOOP
{
    public class LibraryCatalog
    {
        private List<LibraryItem> _items = new List<LibraryItem>();

        // Static property for total number of items (updated when items are created)
        public static int TotalItems = 0;

        public void AddItem(LibraryItem item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            _items.Add(item);

            // Subscribe to availability change event to display notifications
            item.AvailabilityChanged += Item_AvailabilityChanged;
        }

        private void Item_AvailabilityChanged(object sender, AvailabilityChangedEventArgs e)
        {
            // Use string.Format (compatible with VS2010)
            Console.WriteLine(string.Format(
                "[Event] Availability changed: {0} (ID={1}) - Available? {2} - Borrower: {3}",
                e.Title, e.ItemId, e.IsAvailable, e.Borrower));
        }

        public void PrintAll()
        {
            Console.WriteLine("--- List of items in catalog ---");
            for (int i = 0; i < _items.Count; i++)
            {
                LibraryItem it = _items[i];
                it.PrintInfo(); // Polymorphism: correct PrintInfo() is called for each subclass
            }
        }

        public LibraryItem FindById(Guid id)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Id == id)
                {
                    return _items[i];
                }
            }
            return null;
        }

        public List<LibraryItem> SearchByTitle(string query)
        {
            List<LibraryItem> results = new List<LibraryItem>();
            if (string.IsNullOrEmpty(query))
            {
                return results;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                // Use IndexOf with StringComparison for .NET 4
                if (_items[i].Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(_items[i]);
                }
            }
            return results;
        }

        public int CountItems()
        {
            return _items.Count;
        }

        public int CountAvailable()
        {
            int count = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].IsAvailable)
                {
                    count++;
                }
            }
            return count;
        }
    }
}

using System;
using System.Collections.Generic;

namespace LibraryOOP
{
    class Program
    {
        // Entry point for the console application
        static void Main(string[] args)
        {
            // Create the library catalog
            LibraryCatalog catalog = new LibraryCatalog();

            // Create items (Book, Magazine, DVD)
            Book b1 = new Book("Programming Basics", "Ahmed Ali", 420);
            Book b2 = new Book("Software Engineering", "Sameer Khalil", 310);
            Magazine m1 = new Magazine("Tech Magazine", 45);
            DVD d1 = new DVD("Nature Documentary", 90);

            // Add items to the catalog
            catalog.AddItem(b1);
            catalog.AddItem(b2);
            catalog.AddItem(m1);
            catalog.AddItem(d1);

            // Print all items - polymorphism will be clear here
            catalog.PrintAll();

            Console.WriteLine(string.Format("Total items (static property): {0}", LibraryCatalog.TotalItems));

            // Perform some operations to demonstrate events and delegates
            b1.Borrow("Mohammad");
            d1.Borrow("Laila");

            try
            {
                // Trying to borrow a book that is already borrowed will throw an exception
                b1.Borrow("Sarah");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            // Return an item
            b1.Return();

            Console.WriteLine(string.Format("Available items now: {0} out of {1}", catalog.CountAvailable(), catalog.CountItems()));

            // Search for items by title
            List<LibraryItem> results = catalog.SearchByTitle("Programming");
            Console.WriteLine("Search results for titles containing 'Programming':");
            for (int i = 0; i < results.Count; i++)
            {
                results[i].PrintInfo();
            }

            Console.WriteLine("--- End of demonstration ---");

            // Wait for user input before closing so the output can be read
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}

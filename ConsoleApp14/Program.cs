using System;
using System.Collections.Generic;

namespace Adv03
{
    #region BookClass
    public class Book
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public Book(string title, string isbn, DateTime date)
        {
            Title = title;
            ISBN = isbn;
            PublicationDate = date;
        }

        public override string ToString()
        {
            return $"Title: {Title}, ISBN: {ISBN}, Published: {PublicationDate.ToShortDateString()}";
        }
    }
    #endregion

    #region BookFunctionsClass
    public class BookFunctions
    {
        public static string GetTitle(Book B) => B.Title;

        public static string GetISBN(Book B) => B.ISBN;

        public static DateTime GetPublicationDate(Book B) => B.PublicationDate;
    }
    #endregion

    #region LibraryEngineClass
    public class LibraryEngine
    {
        // User-defined delegate type
        public delegate object BookDelegate(Book B);

        public static void ProcessBooks(List<Book> books, BookDelegate fPtr)
        {
            foreach (var b in books)
            {
                Console.WriteLine(fPtr(b));
            }
        }
    }
    #endregion

    #region Program
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("C# Basics", "123-A", new DateTime(2020, 5, 1)),
                new Book("ASP.NET Advanced", "456-B", new DateTime(2021, 6, 10)),
                new Book("Entity Framework", "789-C", new DateTime(2022, 7, 20))
            };

            Console.WriteLine("=== Using User Defined Delegate ===");
            LibraryEngine.BookDelegate fPtr = BookFunctions.GetTitle;
            LibraryEngine.ProcessBooks(books, fPtr);

            Console.WriteLine("\n=== Using BCL Delegate (Func<>) ===");
            Func<Book, object> funcPtr = BookFunctions.GetISBN;
            foreach (var b in books)
                Console.WriteLine(funcPtr(b));

            Console.WriteLine("\n=== Using Anonymous Method ===");
            LibraryEngine.BookDelegate anonPtr = delegate (Book B)
            {
                return BookFunctions.GetISBN(B);
            };
            LibraryEngine.ProcessBooks(books, anonPtr);

            Console.WriteLine("\n=== Using Lambda Expression ===");
            LibraryEngine.BookDelegate lambdaPtr = b => BookFunctions.GetPublicationDate(b);
            LibraryEngine.ProcessBooks(books, lambdaPtr);
        }
    }
    #endregion
}
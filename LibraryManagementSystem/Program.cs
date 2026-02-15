using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    
    internal class Program
    {
        static void AddBook(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("====ADD BOOK=====");

            try
            {
                Console.WriteLine("Enter BOOK ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("enter the book title:");
                string title = Console.ReadLine();

                service.AddBook(id, title);
                Console.WriteLine("Book added  succesfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine("error-" + ex.Message);
            }
            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }

        static void ViewAllBooks(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("====ALL BOOKS====");
            List<Book> books = service.GetAllBooks();
            if (books.Count == 0)
            {
                Console.WriteLine("No books found");
            }
            else
            {
                Console.WriteLine("ID\tTitle\t\t\tStatus\t\tBorrower");
                Console.WriteLine("------------------------------------------------------------");
                foreach (Book book in books)
                {
                    string status = book.IsBorrowed ? "BORROWED" : "AVAILABLE";
                    string borrower = book.IsBorrowed ? book.BorrowerName : "-";
                    Console.WriteLine(book.Id + "\t" + book.Title + "\t\t" + status + "\t" + borrower);
                }
            }
            Console.WriteLine("press any key yo continue...");
            Console.ReadKey();
        }

        static void ViewAvailableBooks(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("===AVAILABLE BOOKS====");
            List<Book> books=service.GetAvailableBooks();
            if (books.Count==0)
            {
                Console.WriteLine("No available books");
            }
            else
            {
                Console.WriteLine("ID\tTitle");
                Console.WriteLine("---------------------------------");
                foreach (Book book in books)
                {
                    Console.WriteLine(book.Id + "\t" + book.Title);
                }
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey ();
        }

        static void ViewBorrowedBooks(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("====Borrowed Books======");
            List<Book> books=service.GetBorrowedBooks();
            if (books.Count == 0)
            {
                Console.WriteLine("no borrowed books");
            }
            else
            {
                Console.WriteLine("ID\tTitle\t\t\tBorrower\tBorrowed\tDue Date");
                Console.WriteLine("---------------------------------------------------------------------");
                foreach(Book book in books)
                {
                    Console.WriteLine(book.Id + "\t" + book.Title + "\t\t" + book.BorrowerName+"\t\t"+
                        book.BorrowedDate.ToString("yyyy-MM-dd")+"\t"+book.DueDate.ToString("yyyy-MM-dd"));

                }
            }
            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }

        static void BorrowBook(LibraryService service)
        {
            Console.Clear ();
            try
            {
                Console.WriteLine("Enter Book ID:");
                INT
            }
        }

        static void Main(string[] args)
        {
            LibraryService libraryService = new LibraryService();

            libraryService.Load();
            bool running = true;
        }
    }
}

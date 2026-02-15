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
                int id = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Entter the borrower name:");
                string borrowerName = Console.ReadLine();

                Console.WriteLine("Enter Borrowed Date(yyyy-mm-dd) or press enter key for todays date");
                string borrowedDateInput = Console.ReadLine();
                DateTime borroweDate;
                if (string.IsNullOrWhiteSpace(borrowedDateInput))
                {
                    borroweDate = DateTime.Now;
                }
                else
                {
                    borroweDate = DateTime.Parse(borrowedDateInput);
                }

                Console.Write("enter number of ays to borrow(default 14)");
                string daysInput = Console.ReadLine();
                int days;
                if (string.IsNullOrWhiteSpace(daysInput))
                {
                    days = 14;
                }
                else
                {
                    days = Convert.ToInt32(daysInput);
                }
                DateTime dueDate = borroweDate.AddDays(days);

                service.BorrowBook(id, borrowerName, borroweDate, dueDate);
                Console.WriteLine("BOOK BORROWED SUCCESFULLY");
                Console.WriteLine("Due date:" + dueDate.ToString(("yyyy-MM-dd")));
            }
            catch(Exception ex)
            {
                Console.WriteLine($"error={ex.Message}");
            }
            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }
        static void ReturnBook(LibraryService service)
        {
            try
            {
                Console.Write("enter the book id you want to return:");
                int id = Convert.ToInt32(Console.ReadLine());
                service.ReturnBooks(id);
                Console.WriteLine("Book returned succesfully");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"error={ex.Message}");
            }
            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }

        static void RemoveBook(LibraryService service)
        {
            try
            {
                Console.WriteLine("enter the book id :");
                int id = Convert.ToInt32(Console.ReadLine());
                service.RemoveBook(id);
                Console.WriteLine("BOOK REMOVED SUCCESFULLY");

            }
            catch(Exception ex)
            {
                Console.WriteLine($"error={ex.Message}");
            }
            Console.WriteLine("press any key to continue");
            Console.ReadKey();
        }

        static void ClearAllData(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("===== Clear All Data =====");
            Console.WriteLine("WARNING: This will delete all books permanently!");
            Console.Write("Are you sure? (yes/no): ");

            string confirmation = Console.ReadLine();

            if (confirmation.ToLower() == "yes")
            {
                service.ClearAllData();
                Console.WriteLine("All data cleared successfully!");
            }
            else
            {
                Console.WriteLine("Operation cancelled.");
            }

            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();

        }

        static void SaveAndExit(LibraryService service)
        {
            Console.Clear();
            Console.WriteLine("saving books...");
            List<Book> books=service.GetAllBooks();
            service.Save(books);
            Console.WriteLine("books saved succesfully");
            Console.WriteLine("press any key to exit");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            LibraryService libraryService = new LibraryService();

            libraryService.Load();
            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("===== Library Management System =====");
                Console.WriteLine("1. Add Book");
                Console.WriteLine("2. View All Books");
                Console.WriteLine("3. View Available Books");
                Console.WriteLine("4. View Borrowed Books");
                Console.WriteLine("5. Borrow Book");
                Console.WriteLine("6. Return Book");
                Console.WriteLine("7. Remove Book");
                Console.WriteLine("8. Clear All Data");
                Console.WriteLine("9. Save and Exit");
                Console.WriteLine("======================================");
                Console.Write("Choose an option: ");

                int choice=Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddBook(libraryService);
                        break;
                    case 2:
                        ViewAllBooks(libraryService);
                        break;
                    case 3:
                        ViewAvailableBooks(libraryService);
                        break;
                    case 4:
                        ViewBorrowedBooks(libraryService);
                        break;
                    case 5:
                        BorrowBook(libraryService);
                        break;
                    case 6:
                        ReturnBook(libraryService);
                        break;
                    case 7:
                        RemoveBook(libraryService);
                        break;
                    case 8:
                        ClearAllData(libraryService);
                        break;
                    case 9:
                        SaveAndExit(libraryService);
                        running = false;
                        break;
                    default:
                        Console.WriteLine("invalid option");
                        Console.WriteLine("press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class LibraryService:IManageLibrary
    {
        private List<Book> books;
        private FileBookStorage storage;

        public LibraryService()
        {
            books = new List<Book>();
            storage = new FileBookStorage("Library.txt");

        }
        public void AddBook(int id, string title)
        {
            foreach(Book book in books)
            {
                if(book.Id== id)
                {
                    throw new ArgumentException("Book with this id alread exists");
                }
            }
            Book newbook = new Book( id, title,false,default(DateTime),default(DateTime),null);
            books.Add(newbook);

        }
        public List<Book> GetAllBooks()
        {
            return books;
        }
        public Book GetBook(int id)
        {
            foreach (Book book in books)
            {
                if(book.Id== id)
                {
                    return book;
                }

            }
            return null;
        }

        public void BorrowBook(int id,string borrowerName,DateTime borrowedDate,DateTime dueDate)
        {
            Book book = GetBook(id);
            if (book == null)
            {
                throw new ArgumentException("Book not found");
            }
            if (book.IsBorrowed)
            {
                throw new ArgumentException("Book is already Borrowed");
            }
            //to remove old books and add updated version
            books.Remove(book);
            Book borrowedBook = new Book(id, book.Title, true, borrowedDate, dueDate, borrowerName);
            books.Add(borrowedBook);
        }
        public void ReturnBooks(int id)
        {
            Book book=GetBook(id);
            if (book == null)
            {
                throw new ArgumentException("Book not found");
            }
            if (!book.IsBorrowed)
            {
                throw new InvalidOperationException("Book is not borrowed");
            }

            //removing old book and adding the returned one
            books.Remove(book);
            Book returnedBook = new Book(id, book.Title, false, default(DateTime), default(DateTime), null);
            books.Add(returnedBook);
        }
        public List<Book> GetBorrowedBooks()
        {
            List<Book> borrowedBooks = new List<Book>();
            foreach (Book book in books)
            {
                if (book.IsBorrowed)
                {
                    borrowedBooks.Add(book);
                }
            }
            return borrowedBooks;
        }

        public List<Book> GetAvailableBooks()
        {
            List<Book> availablebooks = new List<Book>();
            foreach (Book book in books)
            {
                if (!book.IsBorrowed)
                {
                    availablebooks.Add(book);
                }
            }
            return availablebooks;
        }
        public void RemoveBook(int id)
        {
            Book book = GetBook(id);
            if(book == null)
            {
                throw new ArgumentException("Book not found");
            }
            books.Remove(book);
        }

        public void Save(List<Book> books)
        {
            storage.Save(books);
        }
        public List<Book> Load()
        {
            books=storage.Load();
            return books;
        }

        public void ClearAllData()
        {
            books.Clear();
            storage.Clear();
        }
    }
    
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public interface IManageLibrary
    {
        void AddBook( int Id,String Title);
        List<Book> GetAllBooks(); 
        Book GetBook(int Id);
        void BorrowBook(int id, string borrowerName, DateTime borrowedDate, DateTime dueDate);
        void ReturnBooks(int id);
        List<Book> GetBorrowedBooks();
        List<Book> GetAvailableBooks();

        void RemoveBook(int id);

        void Save(List<Book> books);
        List<Book> Load();
        void ClearAllData();

    }
}

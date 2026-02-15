using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }

        public bool IsBorrowed {  get; private set; }

        public DateTime BorrowedDate {  get; private set; }
        
        public DateTime DueDate {  get; private set; }

        public string BorrowerName {  get; private set; }

        public Book(int id , string title, bool isBorrowed,DateTime borroweDate,DateTime dueDate,string borrowerName)
        {
            if (id <= 0)
            {
                throw new ArgumentException("id must be positive");
            }
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("title is required");
            }
            if (isBorrowed&&string.IsNullOrWhiteSpace(borrowerName))
            {
                throw new ArgumentException("borrower name is required");
            }
            Id = id;
            Title = title.ToUpper();
            IsBorrowed = isBorrowed;
            BorrowedDate = borroweDate;
            DueDate = dueDate;
            BorrowerName = borrowerName?.ToUpper();//only calls to upper if not null

        }
    }
}

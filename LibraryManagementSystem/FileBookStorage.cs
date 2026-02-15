using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem
{
    public class FileBookStorage
    {
        private readonly string filePath;

        public FileBookStorage(string filepath)
        {
            this.filePath = filepath;
        }
        public void Save(List<Book> books)
        {
            List<string > lines = new List<string>();
            foreach(Book book in books)
            {
                string borrowedDateStr=book.BorrowedDate.ToString("yyyy-MM-dd");
                string dueDateStr = book.DueDate.ToString("yyyy-MM-dd");
                string borrowerName=book.BorrowerName??"";//using empty string if name not found

                string line= book.Id + "|" + book.Title + "|" + book.IsBorrowed + "|" + borrowedDateStr + "|" + dueDateStr + "|" + borrowerName;
                lines.Add(line);

            }
        }
        public List<Book> Load()
        {
            List<Book> books=new List<Book>();
            if (!File.Exists(filePath))
            {
                return books; //returns empty list if file does not exist
            }
            string[] lines = File.ReadAllLines(filePath);

            foreach(string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)){
                    continue; //for skipping empty line
                }
                string[] parts = line.Split('|');
                if (parts.Length == 0)
                {
                    try
                    {
                        int id = int.Parse(parts[0]);
                        string title = parts[1];
                        bool isBorrowed = bool.Parse(parts[2]);
                        DateTime borrowedDate = DateTime.Parse(parts[3]);
                        DateTime dueDate = DateTime.Parse(parts[4]);
                        string borrowerName = string.IsNullOrWhiteSpace(parts[5]) ? null : parts[5];
                        Book book = new Book(id, title, isBorrowed, borrowedDate, dueDate, borrowerName);

                    }
                    catch (Exception)
                    {
                        continue; //skips invalid lines
                    }
                }
            }
            return books;
        }

        public void Clear()
        {
            File.WriteAllText(filePath, string.Empty);
        }
    }
}

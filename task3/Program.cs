namespace task3;

class Program
{
    
    public class Library
    {
        List<Book> books=new List<Book>();

        public void AddBook(Book book)
        {
            this.books.Add(book);
        }

        public void Add(Book book)
        {
            this.books.Add(book);
        }

        public Book SearchByTitle(string title)
        {
            foreach (var item in this.books)
            {
                if (title==item.title)
                {
                    return item;
                }
            }
            return null;
        }
        public Book SearchByAuther(string auther)
        {
            foreach (var item in this.books)
            {
                if (auther==item.auther)
                {
                    return item;
                }
            }
            return null;
        }

        public string BorrowBook(string title)
        {
           
            foreach (var item in this.books)
            {
                if (title==item.title)
                {
                    if (item.Av)
                    {
                        item.Av=false;
                    
                        return "book Taken" ;
                    }
                    else
                    {
                        return "book already Taken";
                    }
                }
            }
            
            return "Book Not Found";
        }
        public string ReturnBook(string title)
        {
            
            foreach (var item in this.books)
            {
                if (title==item.title)
                {
                    if (!item.Av)
                    {
                        item.Av=true;
                  
                        return "book back";
                        
                    }
                    else
                    {
                        return "book not borrowed";
                    }
                    
                }
            }
            
            return "book not found it";
        }
        
    }
    
    public class Book
    {
        public string title{get;set;}
        public string auther{get;set;}
        public bool Av{get;set;}
        public string ISBN{get;set;}

        public Book(string _title, string _auther, string _ISBN, bool _Av=true)
        {
            this.title = _title;
            this.auther = _auther;
            this.Av = _Av;
            this.ISBN = _ISBN;
        }
        
    }
    
    static void Main(string[] args)
    {
        Library library = new Library();

        // Adding books to the library
        library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
        library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
        library.AddBook(new Book("1984", "George Orwell", "9780451524935",false));

        // Searching and borrowing books
        Console.WriteLine("Searching and borrowing books...");
        Console.WriteLine(library.BorrowBook("The Great Gatsby"));
        Console.WriteLine(library.BorrowBook("1984"));
        Console.WriteLine(library.BorrowBook("Harry Potter"));
        
         // This book is not in the library

        // Returning books
        Console.WriteLine("\nReturning books...");
        Console.WriteLine(library.ReturnBook("The Great Gatsby"));
        Console.WriteLine(library.ReturnBook("Harry Potter"));
        ;
        ; // This book is not borrowed

        Console.ReadLine();
    }
}
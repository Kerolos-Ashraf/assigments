namespace assigment_advanced_c_4
{
    public delegate string BookFuncDelegate(Book book);

    internal class Program
    {
       
             public static void ProcessBooks<T>(List<Book> books, Func<Book, T> selector)
            {
                foreach (var book in books)
                {
                    Console.WriteLine(selector(book));
                }
            }
            static void Main(string[] args)
            {
                var books = new List<Book>
                {
                    new Book("Clean Code",[ "Robert C. Martin" ], "123456", new DateTime(2008, 8, 1),300),
                    new Book("The Pragmatic Programmer",[ "Andrew Hunt"], "654321", new DateTime(1999, 10, 20),560)
                };

            BookFunctions bf = new BookFunctions();

            Console.WriteLine("=== User Defined Delegate (Title) ===");
            BookFuncDelegate titleDelegate = bf.GetTitle;
            foreach (var book in books)
            {
                Console.WriteLine(titleDelegate(book));
            }

            Console.WriteLine("=== Built-in Delegate (Author) ===");
            ProcessBooks(books, bf.GetAuthor);

            Console.WriteLine("=== Anonymous Method (ISBN) ===");
            ProcessBooks(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("=== Lambda Expression (Publication Date) ===");
            ProcessBooks(books, b => b.PublicationDate);

        }
    }
}

namespace Advanced03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new()
                {
                    new Book("C# in Depth", "123-456", new string[] { "Jon Skeet" }, new DateTime(2019, 5, 1), 49.99m),
                    new Book("Pro ASP.NET Core", "789-012", new string[] { "Adam Freeman" }, new DateTime(2020, 3, 15), 59.99m),
                };
            BookFunctions bookFunctions = new BookFunctions();
            LibraryEngine.ProcessBooksBCL(books, bookFunctions.GetTitle);
            LibraryEngine.ProcessBooks(books, bookFunctions.GetISBN);
            LibraryEngine.ProcessBooksBCL(books, delegate (Book book) { return book.ISBN; });
            LibraryEngine.ProcessBooksBCL(books, book => book.PublicationDate);
        }
    }
}

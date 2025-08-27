using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced03
{
    internal class LibraryEngine
    {
        public delegate string BookDelegate(Book book);
        public static void ProcessBooks(List<Book> books, BookDelegate bookDelegate)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(bookDelegate(book));

            }


        }
        public static void ProcessBooksBCL<T>(List<Book> books, Func<Book, T> func)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(func(book));
            }
        }
    }
}

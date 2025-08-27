using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced03
{
    internal class BookFunctions
    {
        public string GetTitle(Book book) => book.Title;
        public string GetISBN(Book book) => book.ISBN;
        public DateTime GetPublicationDate(Book book) => book.PublicationDate;

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced03
{
    internal class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string []Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string isbn, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = isbn;
            Title = title;
            Authors = authors;
            PublicationDate = publicationDate;
            Price = price;
        }
        public override string ToString()
        {
            return $"{Title} by {string.Join(", ", Authors)} (ISBN: {ISBN}), Published on {PublicationDate.ToShortDateString()}, Price: ${Price}";
        }



    }
}

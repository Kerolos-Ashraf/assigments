using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_advanced_c_4
{
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }
        public Book(string title, string[] author, string isbn, DateTime publicationDate , decimal price)
        {
            Title = title;
            Authors = author;
            ISBN = isbn;
            PublicationDate = publicationDate;
            Price = price;
        }


    }
}

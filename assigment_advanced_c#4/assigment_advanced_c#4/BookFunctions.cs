using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assigment_advanced_c_4
{
    public class BookFunctions
    {
         public string GetTitle(Book b)
        {
            return b.Title;
        }

        public string GetAuthor(Book b)
        {
            foreach (var item in b.Authors)
            {
                return item;
            }
            return "no author";
            
        }

        public string GetISBN(Book b)
        {
            return b.ISBN;
        }

        public DateTime GetPublicationDate(Book b)
        {
            return b.PublicationDate;
        }
    }
}

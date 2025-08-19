using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanc3
{
    internal class Book
    {
        #region Part01

        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public double Price { get; set; }
        public Book(string ISBN, string Title, string[] Authors, DateTime PublicationDate, double Price)
        {
            this.ISBN = ISBN;
            this.Title = Title;
            this.Authors = Authors;
            this.PublicationDate = PublicationDate;
            this.Price = Price;
        }
        public override string ToString() => $"International Standard Book Number=>{ISBN}\n Title=>{Title}\n Author=>{Authors}\n Publication Date=>{PublicationDate}\nPrice=>{Price}";
        #endregion
    }
}

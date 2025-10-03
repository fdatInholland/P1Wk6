using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P1Wk6
{
    public class BookV2
    {
        public string ISBN { get; } //read only property
        public string Title { get; } //read only property
        public string Author { get; } //read only property

        private double _price;

        public BookV2(string iSBN, string title, string author)
        {
            ISBN = iSBN;
            Title = title;
            Author = author;
        }

        public double Price
        {
            get
            {
                return _price;
            }
            set
            {
                if (value < 0)
                {
                    return;
                }
                _price = value;
            }
        }
    }
}

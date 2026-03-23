using System;
using System.Collections.Generic;
using System.Text;

namespace Class
{
    internal class book
    {
        public string title;
        public string author;
        public int year;

        public void getinfo()
        {
            Console.WriteLine(title + " " + author + " " + year);
        }
       
    }
}

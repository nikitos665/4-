using System;
using System.Collections.Generic;
using System.Text;

namespace class2
{
    internal class Visitor
    {
        static int count = 0;
        public string name;
       public Visitor(String name)
        {
            this.name = name;  
            counter();
        }
        void counter ()
        {
            count++;
        }
        public void printinfo()
        {
            Console.WriteLine(name);
        }
        public void ShowTotalVisitorst()
        {
            Console.WriteLine(count);
        }
    }
}

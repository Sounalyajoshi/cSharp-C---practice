using System;
using System.Collections.Generic;
using System.Text;

namespace Dependency_Injection
{
   public  interface IBook
    {
        void DisplayBook();
    }

   public  class Book:IBook
    {
        public void DisplayBook()
        {
            Console.WriteLine(" book name is ramayana");
        }
    }

  
}

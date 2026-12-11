using System;
using System.Collections.Generic;
using System.Text;

namespace Dependency_Injection
{
    public class Library
    {
        IBook _book;

        public Library(IBook book)
        {
            _book = book;
        }

        public void getBook()
        {
            _book.DisplayBook();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    public  interface Iprinter
    {
        void print();
    }
    

    public interface Iscanner
    {
        void scan();

    }

    public interface IFax
    {
        void fax();
    }


     public class simpleprinter : Iprinter
    {
        public void print()
        {
            Console.WriteLine("its start printing");
        }
    }

     public class simpleScanner:Iscanner
    {
        public void scan()
        {
            Console.WriteLine("its start scanning");
        }
    }


    public class SimpleFax : IFax
    {
        public void fax()
        {
            Console.WriteLine("sending fax.....");
        }
    }

    public class ispProgram
    {
        static void Main()
        {
            Iprinter printer  = new simpleprinter();
            printer.print();

            Iscanner scanner = new simpleScanner();
            scanner.scan();

            IFax fax=  new SimpleFax();
            fax.fax();
        }
    }
}

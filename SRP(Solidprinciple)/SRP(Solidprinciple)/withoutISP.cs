using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    public interface Imachine
    {
        void print();
        void scan();
        void fax();
    }


    public class simplePrinter:Imachine
    {
       public void print()
        {
            Console.WriteLine("its start printing.....");

        }
        // forcing to implement this method
        public void scan()
        {
            Console.WriteLine("its not scanning");

        }

        // forcing to implement this method
        public void fax()
        {
            Console.WriteLine("its  not fax");

        }


    }
    public class PrinterProgram
    {
        static void Main()
        {
            Imachine machine = new simplePrinter();
            machine.print();
            machine.scan();
            machine.fax();
        }
    }

}

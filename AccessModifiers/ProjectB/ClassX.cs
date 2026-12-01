using ProjectA;
using System;


namespace ProjectB
{
    class ClassX:ClassA
    {
        void printClassAmembers()
        {
            Console.WriteLine("inside class x");
            //  Console.WriteLine(name); //error: 'class A  name is private and not accesseble in dervied classX
            Console.WriteLine(address);
            //Console.WriteLine(email); //internal: accesseble within same asembly only so not acceesble in classX

            Console.WriteLine(personname);
            Console.WriteLine(publicname);


        }
    }
}


using System;


namespace ProjectA
{
 class ClassB : ClassA
    {

        void printDerivedClassMembers()
        {
            Console.WriteLine("inside class B");
            // Console.WriteLine(name); //error:'class A  name is private and not accesseble in dervied classB


            Console.WriteLine(address); //protected:address access within class and derived class only

            Console.WriteLine(email); //internal: accesseble within same asembly only

            Console.WriteLine(personname);

            Console.WriteLine(publicname);

        }
    }
}

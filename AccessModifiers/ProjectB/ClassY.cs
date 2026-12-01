using ProjectA;
using System;

namespace ProjectB
{
    class ClassY
    {
        public void printClassAmembers()
        {
            Console.WriteLine("inside class Y ");
            ClassA classA = new ClassA();  // because its independent class and not derived class of classA so we can create object of class
                                           // Console.WriteLine(classA.name);//error: classA name is private not access in Class y


            //  Console.WriteLine(classA.address);// independent calss so address  not access here 

            //Console.WriteLine(ClassA.email); //internal: accesseble within same asembly only so we can access in classY 

            //Console.WriteLine(classA.personname); //protected internal: accesseble within same
            //asembly and derived class only  accesse it.

            Console.WriteLine(classA.publicname);


        }
    }
}
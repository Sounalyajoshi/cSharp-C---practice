using System;
using System.Xml.Linq;


namespace ProjectA
{
  class ClassC
    {
        void PrintClassMembers()
        {
            Console.WriteLine("inside class C ");
            ClassA classA = new ClassA();
            //classA.name;// error: classA name is private not access in Class C

            //Console.WriteLine(classA.address); //error: classA address is protected not access in Class C because classC is not
            //derived class of classA

            Console.WriteLine(classA.email);//internal: accesseble within same asembly only

            Console.WriteLine(classA.personname);
            Console.WriteLine(classA.publicname);





        }
    }
}

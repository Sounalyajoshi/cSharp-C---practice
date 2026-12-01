using System;


namespace ProjectA
{
   public class ClassA
    {
        private string name = "private: name access only within class";
        protected string address = "protected:address access within class and derived class only";

        internal string email = "internal: accesseble within same asembly only";

        protected internal string personname="protected internal: accesseble within same asembly and derived class only";

        public string publicname = "public: accesseble anywhere";
        void PrintBaseClassMembers()
        {
            Console.WriteLine("inside classA");
            Console.WriteLine(name);
            Console.WriteLine(address);
            Console.WriteLine(email);
            Console.WriteLine(personname);
            Console.WriteLine(publicname);

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    abstract class Person
   {
         public virtual void ShowRole()
        {
            Console.WriteLine("this is person");
        }
       


    }

    class staff:Person
    {
        public override void ShowRole()
        {
            Console.WriteLine("this is staff member");
        }

        public virtual void PerformTask()
        {
            Console.WriteLine("performing staff task--");
        }


    }

    class chef : staff
    {

        public override void PerformTask()
        {
            Console.WriteLine("performing cooking task--");
        }

        public override void ShowRole()
        {
            Console.WriteLine("this is staff member ->  chef");
        }

    }
    class cleaner : staff
    {
        public override void ShowRole()
        {
            Console.WriteLine("this is staff memeber-> cleaner");
        }

        public virtual void PerformTask()
        {
            Console.WriteLine("cleaning tables--");
        }
    }

    class customer:Person
    {
        public override void ShowRole()
        {
            Console.WriteLine("this is  customer");
        }
        public void orderFood()
        {
            Console.WriteLine("customer orederde his food");
        }

    }

    class PersonProgram
    {
        static void Main()
        {
            staff chef = new chef();
            chef.ShowRole();
            chef.PerformTask();

            staff cleaner = new cleaner();
            cleaner.ShowRole();
            cleaner.PerformTask();

            Person customer = new customer();
            customer.ShowRole();
            customer cust = new customer();
            cust.orderFood();
        }
    }
}

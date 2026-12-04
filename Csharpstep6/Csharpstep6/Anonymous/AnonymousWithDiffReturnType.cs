using System;
using System.Runtime.CompilerServices;


namespace Csharpstep6.Anonymous
{
    delegate string orderDelegate(String orderName);
    class AnonymousWithDiffReturnType
    {
        static void Main()
        {
            orderDelegate takeOrder = delegate (string orderName)
            {
                return "waiter: take order:" + orderName;
            };

            string getOrder=takeOrder("pasta");
            Console.WriteLine(getOrder);

           orderDelegate prepareOrder= delegate (string orderName)
            {
                return "kitchen:prepare the order:" + orderName;
            };

            string prepare= prepareOrder("pasta");
            Console.WriteLine(prepare);


            orderDelegate servedelegate=delegate(string orderName)
            {
                return "waiter:serve's :" + orderName
;
            };

            string waiter= servedelegate("pasta");
            Console.WriteLine(waiter);

        }
    }
}

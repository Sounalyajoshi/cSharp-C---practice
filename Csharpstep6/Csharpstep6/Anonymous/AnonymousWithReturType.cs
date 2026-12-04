using System;


namespace Csharpstep6.Anonymous
{
    delegate void ResturantTask(string taskDetail);
 class Resturant
    {

        public void Run()
        {
            ResturantTask takeOrder= delegate (string orderName)
            {
                Console.WriteLine("Waiter: taking order for " + orderName);

            };
            string order = "pasta";
            takeOrder(order);
        }

    }
}

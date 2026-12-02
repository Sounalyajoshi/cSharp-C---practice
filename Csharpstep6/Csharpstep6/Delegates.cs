using System;

namespace Csharpstep6
{
    // Declaring a delegate
    delegate void KitchenSection(string order);

    class Resturant
    {
        public void mainCourseSection(string order)
        {
            Console.WriteLine($"Your main course is preparing: {order}");
        }

        public void dessertSection(string order)
        {
            Console.WriteLine($"Your dessert is preparing: {order}");
        }

        public void drinksSection(string order)
        {
            Console.WriteLine($"Your drinks are preparing: {order}");
        }
    }

}
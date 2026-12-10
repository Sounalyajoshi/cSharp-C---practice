using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    class Order
    {
        public int orderId { get; set; }
        public string productName { get; set; }
        public double Price { get; set; }
        public int quantity { get; set; }


        

        public void CalculateTotal()
        {
            double total = Price * quantity;
            Console.WriteLine(total);
        }

        public void takeOrder()
        {
            Console.WriteLine("take order");

        }

        
        public void SendEmail()
        {
            Console.WriteLine("order confirmation email sent");
        }

    }
    public class withoutSrpProgram
    {
        static void Main()
        {
            Order order = new Order
            {
                orderId = 1,
                productName = "Doll",
                Price = 500,
                quantity = 2

            };

           
            order.SendEmail();
            order.takeOrder();
            order.CalculateTotal();

        }
    }
}
// problem: all responsiblity are under one class its not goo approach 

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    public class OrderWithSRP
    {
        public int orderId { get; set; }
        public string productName { get; set; }
        public double Price { get; set; }
        public int quantity { get; set; }
    }

    public class OrderService
    {
        //public double CalculateTotal(OrderWithSRP order)
        //{
        //    double Total = order.Price * order.quantity;
        //    return Total;
        //}

        public double CalculateTotal(double price,int quantity)
        {
            double Total= price * quantity;
            return Total;
        }
    }

    public class OrderTake
    {
        public void takeOrder(OrderWithSRP order)
        {
            Console.WriteLine("waiter take order");
        }
    }

    public class EmailService
    {
        public void SendEmail(OrderWithSRP order)
        {
            Console.WriteLine("confirmation email sent");
        }
    }
    class program
    {
        static void Main()
        {
            OrderWithSRP order = new OrderWithSRP
            {
                orderId = 101,
                productName = "mobile",
                Price = 50000,
                quantity = 2


            };

            OrderService service = new OrderService();
            OrderTake TakeOrder = new OrderTake();
            EmailService email = new EmailService();

            // double total =service.CalculateTotal(order);
            double total = service.CalculateTotal(50000, 2);
            Console.WriteLine("total amount is:" + total);

            TakeOrder.takeOrder(order);
            email.SendEmail(order);









        }
    }
}

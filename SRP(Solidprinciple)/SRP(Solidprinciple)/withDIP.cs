using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    public interface Ipayment  //this interface class common contract for any payment class
    {
        void pay();
    }

    public class Googlepay:Ipayment
    {
        public void pay()
        {
            Console.WriteLine("payment through googlepay");
        }
    }

    public class Phonepay : Ipayment
    {
         public void pay()
        {
            Console.WriteLine("payment through phonepay");
        }
    }

    public class ProductOrder
    {
        private readonly Ipayment payments;
          
        public ProductOrder(Ipayment payment)  // this is constructor
        {
            payments = payment;
        }

        public void placeOrder()
        {
            payments.pay();
        }




    }

    public class PaymentProgram
    {
        static void Main()
        {
            Ipayment payment = new Googlepay();
            ProductOrder order = new ProductOrder(payment);

            order.placeOrder();


            //Ipayment payment = new Phonepay();
            //ProductOrder order = new ProductOrder(payment);

            //order.placeOrder();


        }
    }



    public interface Inotification
    {
        void send();

    }

    public class EmailNotification:Inotification
    {
        public void send()
        {
            Console.WriteLine("email send notification");
        }
    }

     public class SMSnotification:Inotification
      {
        public void send()
        {
            Console.WriteLine("SMS send notification");
        }

      }

    public class NotificationManagaer
    {
        private readonly Inotification _notification;
        public NotificationManagaer(Inotification notification)
        {
            _notification = notification;
        }

        public void SendNotification()
        {
            _notification.send();
        }
    }

    public class NotificationProgram
    {
        static void Main()
        {
            Inotification notification = new EmailNotification();
            NotificationManagaer sent = new NotificationManagaer(notification);
            sent.SendNotification();
        }
    }
}


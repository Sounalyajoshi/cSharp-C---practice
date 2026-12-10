using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SRP_Solidprinciple_.OCP;

namespace SRP_Solidprinciple_
{
    public class OCP
    {
        public interface IPayment
        {
            void Pay();
        }
        public class CashPayment : IPayment
        {
            public void Pay()
            {
                Console.WriteLine("Payment through Cash");
            }
        }
        public class UPIPayment : IPayment
        {
            public void Pay()
            {
                Console.WriteLine("Payment through UPI");
            }
        }

        public class CardPayment : IPayment
        {
            public void Pay()
            {
                Console.WriteLine("Payment through Card");
            }
        }

        public class GooglePayPayment:IPayment
        {
            public void Pay()
            {
                Console.WriteLine("Payment through GooglePayPayment");
            }
        }


    }
    class OCPProgram
    {
        static void Main()
        {
            IPayment payment;

            payment = new CashPayment();
            payment.Pay();

            payment = new UPIPayment();
            payment.Pay();

            payment = new CardPayment();
            payment.Pay();

            payment = new GooglePayPayment(); // this examplefor upcasting

            payment.Pay();
        }
    }
}

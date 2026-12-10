using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
     public class Payment
        {
            public void Pay(string paymentType)
            {
                if (paymentType == "Cash")
                {
                    Console.WriteLine("Payment through Cash");
                }
                else if (paymentType == "UPI")
                {
                    Console.WriteLine("Payment through UPI");
                }
                else if (paymentType == "Card")
                {
                    Console.WriteLine("Payment through Card");
                }
            }
        }
    public class ocpProgram
    {
        static void Main()
        {
            Payment payment = new Payment();
            payment.Pay("Cash");

        }
    }
    
}

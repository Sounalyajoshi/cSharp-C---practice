using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_Solidprinciple_
{
    public class GooglePay
    {
        public void pay()
        {
            Console.WriteLine("payment using googlepay");

        }
        
    }

    public class FoodOrder
    {
        GooglePay payment = new GooglePay();
        public void PlaceOrder()
        {
            payment.pay();
        }
    }


    public class PProgram
    {
       static void Main()
        {
            GooglePay pay = new GooglePay();
            pay.pay();
            FoodOrder food = new FoodOrder();
            food.PlaceOrder();

        }
    }
}

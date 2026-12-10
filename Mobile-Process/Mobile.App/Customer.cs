using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mobile.Controller;
namespace Mobile.App
{
    internal class Customer
    {
        static void Main(string[] args)
        {
            MobileController mobileController = new MobileController();
            mobileController.Recharge("1234567899");
            mobileController.CheckDta("1234567899");


        }
    }
}

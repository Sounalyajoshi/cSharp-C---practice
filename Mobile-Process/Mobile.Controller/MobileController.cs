using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mobile.Services;
namespace Mobile.Controller
{
    public class MobileController
    {
        MobileServices mobileServices;
        public MobileController()
        {
            mobileServices = new MobileServices();
        }
        //MobileServices mobileServices = new MobileServices();

        public void Recharge(string number)
        {
            string result = mobileServices.RechargeMobile(number);
            Console.WriteLine(result);
        }


        public void CheckDta(string number)
        {
            string result = mobileServices.getDtaBalance(number);
            Console.WriteLine(result);
        }
    }
}

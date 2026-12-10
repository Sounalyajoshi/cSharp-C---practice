using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mobile.Repos
{
    public class MobileRepository
    {
        string mobilenumber = "1234567899";
        public string RechargeMobile(string number)
        {
            if(number == mobilenumber)
            {
                return "mobile recharge successfuly amount:300";
            }
            else
            {
                return "mobile number not found";
            }
        }

        //new method added

        public string getDtaBalance(string number)
        {
            if(number == mobilenumber)
            {
                return "your remaining data is 1.5 GB";
            }
            else
            {
                return "not data found";
            }
        }


    }
}

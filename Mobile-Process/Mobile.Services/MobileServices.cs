using Mobile.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mobile.Services;

namespace Mobile.Services
{
    public class MobileServices
    {
        MobileRepository mobileRepository;
        public MobileServices()
        {
            mobileRepository = new MobileRepository();
        }

        //MobileRepository mobileRepository = new MobileRepository();
        public string RechargeMobile(string number)
        {
            return mobileRepository.RechargeMobile(number);
        }


        public string getDtaBalance(string number)
        {
            return mobileRepository.getDtaBalance(number);
        }
    }
}

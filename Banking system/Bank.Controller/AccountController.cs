using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Services;
namespace Bank.Controller
{
    public class AccountController
    {
        public string getBalance(string AccountNumber)
        {
            AccountServices accountServices = new AccountServices();
           return  accountServices.getBalance(AccountNumber);
        }
    }
}

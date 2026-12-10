using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Controller;
namespace Bank.App
{
    internal class UserRequest
    {
        static void Main(string[] args)
        {
            string accountNumber = "SBI12345";   
            AccountController accountController = new AccountController();

           string UserBalance= accountController.getBalance(accountNumber) ;
            Console.WriteLine(UserBalance);
        }
    }
}

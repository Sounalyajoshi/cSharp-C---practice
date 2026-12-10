using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank.Repos
{
    public class AccountRepository
    {
        string AccountNumber = "SBI12345"; // mokupdata
        public string getBalance(string AccountNumber)
        {
           if(AccountNumber == "SBI12345")  
            {
                return "u having the 50000 rupes balance";
            }
           else 
           {
                return "u dont have an account in this bank";
           }
        }
    }
}

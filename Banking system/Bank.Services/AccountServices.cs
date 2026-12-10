using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bank.Repos;
namespace Bank.Services
{
    public class AccountServices
    {

        public string getBalance(string AccountNumber)
        {
            AccountRepository accountRepository = new AccountRepository();
             string getMSG=accountRepository.getBalance(AccountNumber);
            return getMSG;
        }
    }
}

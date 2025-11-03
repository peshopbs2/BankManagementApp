using BankManagementApp.Business.Services;
using BankManagementApp.Data.Entities;
using BankManagementApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementApp.Presentation
{
    public class BankAccountController
    {
        private IBankAccountService _bankAccountService;
        public BankAccountController(IBankAccountService bankAccountService)
        {
            _bankAccountService = bankAccountService;
        }

        public void Start()
        {
            string command = Console.ReadLine();
            while (command != "End")
            {
                if (command == "Index")
                {
                    Index();
                }
                else if (command == "Add")
                {
                    Add();
                }
                else if (command == "Deposit")
                {
                    Deposit();
                }
                command = Console.ReadLine();
            }
        }

        private void Deposit()
        {
            Console.WriteLine("Enter id: ");
            Guid id = Guid.Parse(Console.ReadLine());
            BankAccount? account = _bankAccountService.GetById(id);
            if(account != null)
            {
                Console.WriteLine("Enter amount to deposit:");
                decimal amount = decimal.Parse(Console.ReadLine());
                account.Balance += amount;
                _bankAccountService.Update(account);
            }
            else
            {
                Console.WriteLine("Bank account does not exist");
            }
        }

        private void Add()
        {
            BankAccount account = new BankAccount();
            Console.WriteLine("Enter balance: ");
            account.Balance = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Currency (0 - USD, 1 - EUR, 2 - BGN)");
            account.Currency = Enum.Parse<Currency>(Console.ReadLine());
            _bankAccountService.Add(account);
        }

        public void Index()
        {
            List<BankAccount> accounts = _bankAccountService.GetAll();
            foreach (var account in accounts)
            {
                Console.WriteLine(account);
            }
        }
    }
}

using BankManagementApp.Business.Repositories;
using BankManagementApp.Data.Entities;
using BankManagementApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementApp.Business.Services
{
    public class BankAccountService : IBankAccountService
    {
        private IRepository<BankAccount> _bankAccountRepository;
        public BankAccountService(IRepository<BankAccount> bankAccountRepository)
        {
            _bankAccountRepository = bankAccountRepository;
        }
        public BankAccount Add(BankAccount bankAccount)
        {
            return _bankAccountRepository.Add(bankAccount);
        }

        public BankAccount? Remove(Guid id)
        {
            return _bankAccountRepository.RemoveById(id);
        }

        public List<BankAccount> GetAll()
        {
            return _bankAccountRepository.GetAll();
        }

        public List<BankAccount> GetByCurrency(Currency currency)
        {
            return _bankAccountRepository
                .Filter(account => account.Currency == currency);
        }

        public BankAccount? GetById(Guid id)
        {
            return _bankAccountRepository.GetById(id);
        }

        public BankAccount? Update(BankAccount bankAccount)
        {
            if(bankAccount.Balance < 0)
            {
                throw new InvalidOperationException("Balance shouldn't be negative.");
            }
            return _bankAccountRepository.Update(bankAccount);
        }
    }
}

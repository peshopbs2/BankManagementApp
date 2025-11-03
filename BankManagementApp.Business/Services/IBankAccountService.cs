using BankManagementApp.Data.Entities;
using BankManagementApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankManagementApp.Business.Services
{
    public interface IBankAccountService
    {
        List<BankAccount> GetAll ();
        List<BankAccount> GetByCurrency(Currency currency);
        BankAccount? GetById(Guid id);
        BankAccount Add(BankAccount bankAccount);
        BankAccount? Update(BankAccount bankAccount);
        BankAccount? Remove(Guid id);
    }
}

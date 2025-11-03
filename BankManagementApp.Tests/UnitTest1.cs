using BankManagementApp.Business.Repositories;
using BankManagementApp.Business.Services;
using BankManagementApp.Data.Entities;

namespace BankManagementApp.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void Test1()
        {
            //Arrange
            BankAccount account = new BankAccount();

            account.Balance = 100;
            Repository<BankAccount> bankAccountRepository = new Repository<BankAccount>();
            BankAccountService bankAccountService = new BankAccountService(bankAccountRepository);
            account = bankAccountService.Add(account);
            Guid bankAccountId = account.Id;

            //Act
            account.Balance += 200;
            bankAccountRepository.Update(account);

            //Assert
            BankAccount? updatedAccount = bankAccountRepository.GetById(bankAccountId);
            Assert.NotNull(updatedAccount);
            Assert.Equal(300, updatedAccount.Balance);
        }

        [Fact]
        public void Test2()
        {
            //Arrange
            BankAccount account = new BankAccount();

            account.Balance = 100;
            Repository<BankAccount> bankAccountRepository = new Repository<BankAccount>();
            BankAccountService bankAccountService = new BankAccountService(bankAccountRepository);
            account = bankAccountService.Add(account);
            Guid bankAccountId = account.Id;

            //Act
            account.Balance += (-200);
            Assert.Throws<InvalidOperationException>(() =>
            bankAccountService.Update(account));            
        }
    }
}
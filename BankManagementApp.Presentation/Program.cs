using BankManagementApp.Business.Repositories;
using BankManagementApp.Business.Services;
using BankManagementApp.Data.Entities;
using BankManagementApp.Presentation;

Repository<BankAccount> bankAccountRepository = new Repository<BankAccount>();
BankAccountService bankAccountService = new BankAccountService(bankAccountRepository);
BankAccountController controller = new BankAccountController(bankAccountService);

controller.Start();
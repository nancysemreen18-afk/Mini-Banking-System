using Assignment__MiniBanking.Abstracts;
using Assignment__MiniBanking.Class;

BankAccountBase savings = new SavingsAccount(1000);
BankAccountBase current = new CurrentAccount(1000);

savings.Deposit(200);
savings.Withdraw(300);
savings.PrintDetails();

current.Deposit(200);
current.Withdraw(300);
current.PrintDetails();
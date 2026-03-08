
using Assignment__MiniBanking.Helper;

namespace Assignment__MiniBanking.Abstracts
{
    public abstract class BankAccountBase
    {
        public string AccountNumber { get; private set; }

        private decimal balance;
        public decimal Balance
        {
            get { return balance; }
            protected set
            {
                if (value >= 0)
                    balance = value;
            }
        }
        public BankAccountBase(decimal initialBalance)
        {
            AccountNumber = BankHelper.GenerateAccountNumber();
            Balance = initialBalance;
        }
        public virtual void Deposit(decimal amount)
        {
            if (BankHelper.ValidateAmount(amount))
            {
                Balance = Balance + amount;
                Console.WriteLine($"Deposited {amount}");
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        public abstract void Withdraw(decimal amount);

        public void PrintDetails()
        {
            Console.WriteLine($"Bank: {BankHelper.BankName}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            Console.WriteLine($"Balance: {Balance}");
           
        }
    }
}

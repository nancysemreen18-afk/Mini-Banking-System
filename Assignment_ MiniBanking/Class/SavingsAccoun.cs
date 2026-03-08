

using Assignment__MiniBanking.Abstracts;
using Assignment__MiniBanking.Helper;

namespace Assignment__MiniBanking.Class
{
    public class SavingsAccount : BankAccountBase
    {
        public SavingsAccount(decimal initialBalance) : base(initialBalance)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (!BankHelper.ValidateAmount(amount))
            {
                Console.WriteLine("Invalid amount");
                return;
            }

            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn {amount} from Savings");
            }
            else
            {
                Console.WriteLine("Cannot withdraw more than balance");
            }
        }
    }
}
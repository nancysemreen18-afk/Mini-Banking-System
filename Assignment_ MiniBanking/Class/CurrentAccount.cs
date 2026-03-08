
using Assignment__MiniBanking.Abstracts;
using Assignment__MiniBanking.Helper;

namespace Assignment__MiniBanking.Class
{
    public class CurrentAccount : BankAccountBase
    {
        private const decimal overdraft = 500;

        public CurrentAccount(decimal initialBalance) : base(initialBalance)
        {
        }

        public override void Withdraw(decimal amount)
        {
            if (!BankHelper.ValidateAmount(amount))
            {
                Console.WriteLine("Invalid amount");
                return;
            }

            if (Balance - amount >= -overdraft)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrawn {amount} from Current");
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded");
            }
        }
    }
}

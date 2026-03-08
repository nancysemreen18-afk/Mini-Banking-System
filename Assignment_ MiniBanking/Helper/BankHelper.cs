
namespace Assignment__MiniBanking.Helper
{
    public static class BankHelper
    {
        public const string BankName = "Mini Bank";
       public static string GenerateAccountNumber()
        {
            Random rand = new Random();
            return "ACC" + rand.Next(10000, 99999);
        }
      public static bool ValidateAmount(decimal amount)
        {
            return amount > 0;
        }
    }
}

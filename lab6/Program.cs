using System;
using System.Text;

namespace Lab6
{
    interface IBankPayment
    {
        bool Pay(decimal amount);
        decimal GetBalance();
    }

    class BankAccount : IBankPayment
    {
        private decimal _balance;

        public BankAccount(decimal balance)
        {
            _balance = balance;
        }

        public bool Pay(decimal amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
                Console.WriteLine("З рахунку списано " + amount + " грн.");
                return true;
            }
            else
            {
                Console.WriteLine("Недостатньо коштів на рахунку.");
                return false;
            }
        }

        public decimal GetBalance()
        {
            return _balance;
        }
    }

    class BankCheck : IBankPayment
    {
        private BankAccount _bankAccount;

        public BankCheck(BankAccount bankAccount)
        {
            _bankAccount = bankAccount;
        }

        public bool Pay(decimal amount)
        {
            Console.WriteLine("Оплата банківським чеком на суму " + amount + " грн.");
            return _bankAccount.Pay(amount);
        }

        public decimal GetBalance()
        {
            return _bankAccount.GetBalance();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            BankAccount bankAccount = new BankAccount(1000m);
            IBankPayment bankCheck = new BankCheck(bankAccount);

            Console.WriteLine("Початковий баланс: " + bankCheck.GetBalance() + " грн.");

            while (true)
            {
                Console.Write("Введіть суму чеку: ");
                decimal amount = Convert.ToDecimal(Console.ReadLine());

                if (!bankCheck.Pay(amount))
                {
                    break;
                }

                Console.WriteLine("Залишок коштів: " + bankCheck.GetBalance() + " грн.");
            }

            Console.WriteLine("Програма завершена.");
        }
    }
}

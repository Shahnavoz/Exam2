using System;

namespace ExamTasks
{
    public class BankAccount
    {
        public string AccountNumber { get; }
        double _balance;

        public BankAccount(string accountNumber, double balance)
        {
            AccountNumber = accountNumber;
            _balance = balance;
        }


        public void Deposit(double amount)
        {
            if (_balance > 0)
            {
                _balance += amount;
            }
        }

        public void Withdraw(double amount)
        {
            if (_balance >= amount)
            {
                _balance -= amount;
            }
            else
            {
                System.Console.WriteLine("Недостаточно средств!");
            }
        }

        public void ShowBalance()
        {
            System.Console.WriteLine($"Balance:{_balance}");
        }
    }
}
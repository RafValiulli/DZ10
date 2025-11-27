using System;

namespace TumakovBankClasses
{
    public class BankAccount
    {
        public int AccountNumber { get; private set; }
        public string Owner { get; set; }
        public decimal Balance { get; private set; }

        // internal-конструктор: доступен только внутри сборки
        internal BankAccount(int accountNumber, string owner, decimal initialBalance)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть положительной.");
            Balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма должна быть положительной.");
            if (amount > Balance)
                return false;
            Balance -= amount;
            return true;
        }
        // Переопределение оператора ==
        public static bool operator ==(BankAccount left, BankAccount right)
        {
            if (ReferenceEquals(left, right))
                return true;
            if (left is null || right is null)
                return false;
            return left.AccountNumber == right.AccountNumber && left.Owner == right.Owner && left.Balance == right.Balance;
        }

        // Переопределение оператора !=
        public static bool operator !=(BankAccount left, BankAccount right)
        {
            return !(left == right);
        }

        // Переопределение метода Equals
        public override bool Equals(object obj)
        {
            if (obj is null)
                return false;
            if (ReferenceEquals(this, obj))
                return true;
            if (obj.GetType() != this.GetType())
                return false;
            return this == (BankAccount)obj;
        }

        // Переопределение GetHashCode
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + AccountNumber.GetHashCode();
                hash = hash * 23 + (Owner?.GetHashCode() ?? 0);
                hash = hash * 23 + Balance.GetHashCode();
                return hash;
            }
        }

        // Переопределение ToString
        public override string ToString()
        {
            return $"Счёт №{AccountNumber}, владелец: {Owner}, баланс: {Balance:C}";
        }
    }
}

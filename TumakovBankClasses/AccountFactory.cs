using System;
using System.Collections;

namespace TumakovBankClasses
{
    public static class AccountFactory
    {
        // Хеш‑таблица для хранения счетов: ключ — номер счёта, значение — объект счёта
        private static Hashtable accounts = new Hashtable();

        // Перегруженные методы CreateAccount
        public static int CreateAccount(string owner, decimal initialBalance)
        {
            int accountNumber = GenerateAccountNumber();
            var account = new BankAccount(accountNumber, owner, initialBalance);
            accounts[accountNumber] = account;
            return accountNumber;
        }

        public static int CreateAccount(string owner)
        {
            return CreateAccount(owner, 0M);
        }

        // Генератор номера счёта (упрощённый)
        private static int GenerateAccountNumber()
        {
            // В реальной системе тут может быть UUID или иной механизм
            return Guid.NewGuid().ToString().Length;
        }

        // Метод закрытия счёта
        public static bool CloseAccount(int accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }

        // Вспомогательный метод для получения счёта (для тестов)
        public static BankAccount GetAccount(int accountNumber)
        {
            return accounts[accountNumber] as BankAccount;
        }
    }
}

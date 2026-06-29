using System;
using System.Collections.Generic;

public static class AccountUtil
{
    public static void Display<AccountType>(List<AccountType> accountsList) where AccountType : Account
    {
        Console.WriteLine($"\n=== {typeof(AccountType).Name}s ==========================================");
        foreach (var singleAccount in accountsList)
        {
            Console.WriteLine(singleAccount);
        }
    }

    public static void Deposit<AccountType>(List<AccountType> accountsList, double amount) where AccountType : Account
    {
        Console.WriteLine($"\n=== Depositing to {typeof(AccountType).Name}s =================================");
        foreach (var singleAccount in accountsList)
        {
            if (singleAccount.Deposit(amount))
                Console.WriteLine($"Deposited {amount} to {singleAccount}");
            else
                Console.WriteLine($"Failed Deposit of {amount} to {singleAccount}");
        }
    }

    public static void Withdraw<AccountType>(List<AccountType> accountsList, double amount) where AccountType : Account
    {
        Console.WriteLine($"\n=== Withdrawing from {typeof(AccountType).Name}s ==============================");
        foreach (var singleAccount in accountsList)
        {
            if (singleAccount.Withdraw(amount))
                Console.WriteLine($"Withdrew {amount} from {singleAccount}");
            else
                Console.WriteLine($"Failed Withdrawal of {amount} from {singleAccount}");
        }
    }
}
using System;

public class TrustAccount : SavingsAccount
{
    private const double BonusAmount = 50.0;
    private const double BonusThreshold = 5000.0;
    private const int MaxWithdrawals = 3;
    private const double MaxWithdrawalPercent = 0.20;

    public int WithdrawalCount { get; private set; }

    public TrustAccount(string name = "Unnamed Trust Account", double balance = 0.0, double interestRate = 0.0)
        : base(name, balance, interestRate)
    {
        WithdrawalCount = 0;
    }

    public void ResetYearlyWithdrawals()
    {
        WithdrawalCount = 0;
    }

    public override bool Deposit(double amount)
    {
        if (amount >= BonusThreshold)
        {
            return base.Deposit(amount + BonusAmount);
        }
        return base.Deposit(amount);
    }

    public override bool Withdraw(double amount)
    {
        if (WithdrawalCount >= MaxWithdrawals)
        {
            return false;
        }

        if (amount > (Balance * MaxWithdrawalPercent))
        {
            return false;
        }

        if (base.Withdraw(amount))
        {
            WithdrawalCount++;
            return true;
        }
        return false;
    }

    public override string ToString()
    {
        return $"[TrustAccount: {Name}: {Balance}, Interest Rate: {InterestRate}%, Withdrawals: {WithdrawalCount}]";
    }
}
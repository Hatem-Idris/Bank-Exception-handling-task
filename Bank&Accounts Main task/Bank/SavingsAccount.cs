public class SavingsAccount : Account
{
    public double InterestRate { get; set; }

    public SavingsAccount(string name = "Unnamed Savings Account", double balance = 0.0, double interestRate = 0.0)
        : base(name, balance)
    {
        InterestRate = interestRate;
    }

    public override bool Deposit(double amount)
    {
        if (amount < 0)
            return false;

        double interest = amount * (InterestRate / 100);
        return base.Deposit(amount + interest);
    }

    public override string ToString()
    {
        return $"[SavingsAccount: {Name}: {Balance}, Interest Rate: {InterestRate}%]";
    }
}
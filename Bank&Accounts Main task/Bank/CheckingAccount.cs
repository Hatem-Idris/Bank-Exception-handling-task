public class CheckingAccount : Account
{
    private const double Fee = 1.50;

    public CheckingAccount(string name = "Unnamed Checking Account", double balance = 0.0)
        : base(name, balance)
    {
    }

    public override bool Withdraw(double amount)
    {
        return base.Withdraw(amount + Fee);
    }

    public override string ToString()
    {
        return $"[CheckingAccount: {Name}: {Balance}]";
    }
}
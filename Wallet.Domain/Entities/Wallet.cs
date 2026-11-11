namespace Wallet.Domain.Entities;

public class Wallet
{
    public int Id { get; private set; }
    public string Owner { get; set; }
    public decimal Balance { get; private set; }

    private Wallet(){}

    public Wallet(string owner)
    {
        if (string.IsNullOrEmpty(owner))
        {
            throw new ArgumentException("Owner Invalido.");
        }
        Owner = owner;
        Balance = 0;
    }
    public void Deposit(decimal amount)
    {
        if(amount <= 0)
        {
            throw new InvalidOperationException("Amount is invalid");
        }
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new InvalidOperationException("Amount is invalid");
        }

        Balance -= amount;
    }
}
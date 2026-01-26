BankAccount account = new BankAccount();
account.Deposit(100);
Console.WriteLine($"Balance: {account.Balance}");

class BankAccount
{
    private decimal _balance;
    public decimal Balance => _balance;
    public void Deposit(decimal amount) => _balance += amount;
}

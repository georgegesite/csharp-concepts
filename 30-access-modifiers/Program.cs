BankAccount account = new BankAccount();
account.Deposit(100);
Console.WriteLine(account.GetBalance());
account.Deposit(150);
Console.WriteLine(account.GetBalance());

class BankAccount
{
    private decimal balance;
    public void Deposit(decimal amount) => balance += amount;
    public decimal GetBalance() => balance;
}

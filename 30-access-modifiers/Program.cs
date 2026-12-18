// Access modifiers control which code can use a member. The calling code can use public Deposit
// and GetBalance. Only the BankAccount class can directly access its private balance field in
// this example.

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

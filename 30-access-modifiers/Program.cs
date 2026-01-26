BankAccount account = new BankAccount();
account.Deposit(100);

class BankAccount
{
    private decimal balance;
    public void Deposit(decimal amount) => balance += amount;
    public decimal GetBalance() => balance;
}

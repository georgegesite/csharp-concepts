// Encapsulation keeps state behind operations the class controls. The caller reads Balance and
// changes it through Deposit, where the class could enforce rules in one place.

BankAccount account = new BankAccount();
account.Deposit(100);
account.Deposit(50);
Console.WriteLine($"Balance: {account.Balance}");

class BankAccount
{
    private decimal _balance;
    // The expression-bodied property only has a getter. The caller can read it, while Deposit can
    // update the private field.
    public decimal Balance => _balance;
    public void Deposit(decimal amount) => _balance += amount;
}

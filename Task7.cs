 BankAccount a1 = new BankAccount("AZOO1", "John Doe", 500);
 BankAccount a2 = new BankAccount("AZOO2", "Jane Smith", 1000);
 
a1.Deposit(200);
a1.Withdraw(100);
a1.Withdraw(900);
a1.Deposit(-50);
a1.ShowBalance();

a2.Withdraw(500);
a2.ShowBalance();

public class BankAccount
{
    private string accountNumber;
    private string accountHolder;
    private decimal balance;
    public BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = initialBalance;
    }
    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine($"Deposited {amount:C} to account {accountNumber}. New balance: {balance:C}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be positive.");
        }
    }
    public void Withdraw(decimal amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine($"Withdrew {amount:C} from account {accountNumber}. New balance: {balance:C}");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Insufficient funds for withdrawal.");
        }
        else
        {
            Console.WriteLine("Withdrawal amount must be positive.");
        }
    }
    public void ShowBalance()
    {
        Console.WriteLine($"Account {accountNumber} held by {accountHolder} has a balance of {balance:C}");
    }
}

namespace C_T_16;

public class PaymentCard
{
    public double balance { get; set; }
    public PaymentCard(double money)
    {
        balance = money;
    }
    public void AddMoney(double amount)
    {
        if (amount > 0)
            balance += amount;
    }
    public bool TakeMoney(double amount)
    {
        if (amount > 0 && balance >= amount)
        {
            balance -= amount;
            return true;
        }
        return false;
    }
}

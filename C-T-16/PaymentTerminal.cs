namespace C_T_16;

public class PaymentTerminal
{
    public double money { get; set; }
    public int lunches { get; set; }
    public PaymentTerminal()
    {
        money = 1000;
        lunches = 0;
    }
    public double EatLunch(double cash)
    {
        double price = 10;
        if (cash >= price)
        {
            money += price;
            lunches++;
            return cash - price;
        }
        return cash;
    }
    public bool EatLunch(PaymentCard paycard)
    {
        double price = 10;
        if (paycard.TakeMoney(price))
        {
            lunches++;
            return true;
        }
        return false;
    }
    public void AddMoneyToCard(PaymentCard paycard, double amount)
    {
        if (amount > 0)
        {
            paycard.AddMoney(amount);
            money += amount;
        }
    }
}

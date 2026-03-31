namespace C_T_16;

public class Counter
{
    public int value { get; set; }

    public Counter()
    {
        value = 0;
    }
    public Counter(int startValue)
    {
        value = startValue;
    }
    public void Increase()
    {
        value++;
    }
    public void Decrease()
    {
        value--;
    }
    public void Increase(int f)
    {
        if (f >= 0)
            value += f;
    }
    public void Decrease(int f)
    {
        if (f >= 0)
            value -= f;
    }
}

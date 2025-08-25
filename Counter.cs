public class Counter
{
    private static int count = 0;

    public void Increase()
    {
        count++;
    }

    public static int GetCount()
    {
        return count;
    }
}

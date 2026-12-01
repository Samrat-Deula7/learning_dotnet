
using System.Security.Cryptography.X509Certificates;

var numbers = new List<int> { 1, 4, 6, -1, 12, 44, -8, -19 };
bool shallAddPositiveOnly = true;

int sum;

if (shallAddPositiveOnly)
{
    sum = new PositiveNumberSumCalculator().Calculate(numbers);
}
else
{
    sum = new NumberSumCalculator().Calculate(numbers);
}

Console.WriteLine("Sum is :" + sum);

public class NumberSumCalculator
{
    public int Calculate(List<int> numbers)
    {
        int sum = 0;
        foreach (var number in numbers)
        {
            if (ShallBeAdded(number))
            {
                sum += number;

            }
        }
        return sum;
    }
    public virtual bool ShallBeAdded(int number)
    {
        return true;
    }
}
public class PositiveNumberSumCalculator : NumberSumCalculator
{
    public override bool ShallBeAdded(int number)
    {
        return number > 0;
    }
}

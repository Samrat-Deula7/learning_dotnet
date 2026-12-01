
using System.Security.Cryptography.X509Certificates;

var numbers = new List<int> { 1, 4, 6, -1, 12, 44, -8, -19 };
bool shallAddPositiveOnly = true;

NumberSumCalculator calculator = shallAddPositiveOnly ? new PositiveNumberSumCalculator() : new NumberSumCalculator();

int sum = calculator.Calculate(numbers);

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

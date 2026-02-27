using System.Numerics;

namespace Practice1Library;

public class Factorial
{
    public long CalculateFactorial(int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("Факториал отрицательного числа не определен.");
        }

        if (n >= 20)
        {
            throw new OverflowException("Факториал для " + n + " слишком велик для типа long."); 
        }

        long result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }



    public static BigInteger FactorialBig(int n)
    {
        if (n < 0)
            throw new ArgumentException("n должно быть неотрицательным.", nameof(n));

        BigInteger result = 1;
        for (int i = 2; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
}


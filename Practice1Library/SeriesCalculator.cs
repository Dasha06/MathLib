namespace Practice1Library;

public class SeriesCalculator
{
    public static double SumOfGeometricProgression(double firstTerm, double ratio, int n)
    {
        if (n < 0)
        {
            throw new ArgumentException("Количество членов прогрессии не может быть отрицательным.");
        }

        double sum = 0;
        if (Math.Abs(ratio - 1.0) < 0.000001) sum = firstTerm * n;
            
        return firstTerm * (1 - Math.Pow(ratio, n)) / (1 - ratio);
    }

    public static double SumOfSeries(Func<int, double> termFormula, int n)
    {
        if (termFormula == null)
        {
            throw new ArgumentException("Формула члена ряда не может быть null.");
        }
        if (n < 0)
        {
            throw new ArgumentException("Количество членов ряда не может быть отрицательным.");
        }
            
        double sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum = sum + termFormula(i);
        }
        return sum;
    }
}
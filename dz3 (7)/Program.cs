using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        int start = 0;
        int end = 1000;

        int primeCount = 0;

        Task<int> primeTask = Task.Run(() =>
        {
            int count = 0;
            for (int i = start; i <= end; i++)
            {
                if (IsPrime(i))
                {
                    count++;
                }
            }
            return count;
        });

        primeCount = primeTask.Result;

        Console.WriteLine($"Кількість простих чисел від {start} до {end}: {primeCount}");
    }

    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int limit = (int)Math.Sqrt(number);
        for (int i = 3; i <= limit; i += 2)
        {
            if (number % i == 0) return false;
        }
        return true;
    }
}

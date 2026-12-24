using System;

namespace ZalinaExam
{
    class Program
    {
        static void Main()
        {
            int a = 5, b = 10;
            int result = Add(a, b);
            Console.WriteLine($"Сумма {a} и {b} равна {result}");
        }

        static int Add(int x, int y)
        {
            return x + y;
        }
    }
}
using System.Text;
using Common;

namespace laba1._1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            double a;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out a)) ;
            double b;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out b)) ;
            double c;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out c)) ;
            Console.WriteLine($"Значение функции для переменных {a} {b} {c}: {F (a,b,c) }");
        }

        static double F (double a, double b, double c)
        {
            a = a * a; b=b*b; c = c * c;
            return b + Math.Exp(c)-a/(a-b);
        }
    }
}

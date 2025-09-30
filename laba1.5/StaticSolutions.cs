using laba1._4;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public static class StaticSolutions
    {
        public const string Separator = "=======================";
        public static void laba10 () => Console.WriteLine("Hello, World! It's Golovina Elizaveta, IVT-23");
        public static void laba11()
        {
            double a;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out a)) ;
            double b;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out b)) ;
            double c;
            if (CommonTools.ReadNumber<double>("Введите число типа double  ", out c)) ;
            Console.WriteLine($"Значение функции для переменных {a} {b} {c}: {F(a, b, c)}");
        }
        static double F(double a, double b, double c)
        {
            a = a * a; b = b * b; c = c * c;
            return b + Math.Exp(c) - a / (a - b);
        }
        public static void laba12()
        {
            double d;
            Common.CommonTools.ReadNumber<Double>("Введите длину в сантиметрах: ", out d);
            var i = d / 2.54;
            int f = (int)i / 12;
            i = i % 12;
            var ff = "";
            var ii = "";
            if (f > 1 & i > 1)
            {
                ff = $"{f} feet";
                ii = $"{i} inches";
            }
            Console.WriteLine($"{ff} {ii}");
        }
        public static void laba13()
        {
            double xn, xk, x, S, Y, f, h;
            int n, N, i;
            CommonTools.ReadNumber<double>("Введите начальное значение: ", out xn);
            CommonTools.ReadNumber<double>("Введите конечное значение: ", out xk);

            h = (xk - xn) / 10;
            for (x = xn; x <= xk; x += h)
                Console.WriteLine(
                    "При x = {0,4:f1}, COS(x) = {1,7: #0.00000;-0.00000}, C(x) = {2,7: #0.00000;-0.00000}",
                    x, Math.Cos(x), CosAsRow(x));
        }
        static double CosAsRow(double x)
        {
            // сводим x к диапазону [-π, π] для улучшения точности
            x = x % (2 * Math.PI);
            if (x > Math.PI) x -= 2 * Math.PI;
            if (x < -Math.PI) x += 2 * Math.PI;

            double a = 1;
            double S = a;
            for (int n = 1; n <= 8; n++)
            {
                a *= -x * x / ((2 * n) * (2 * n - 1));
                S += a;
            }
            return S;
        }
        
        public static void laba14()
        {
            int r , c, m;
            CommonTools.ReadNumber<int>("Rows", out r);
            CommonTools.ReadNumber<int>("Columns", out c);
            CommonTools.ReadNumber<int>("Max data value", out m);
            var original = ArrayTools.GetArray(r,c,m);
            ArrayTools.WriteArray(original);
            ArrayTools.WriteArray(ArrayTools.SwapRowsSafe(original));
            Console.ReadKey();
        }
    }
}

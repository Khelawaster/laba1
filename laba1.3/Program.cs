using System;
using Common;
public class MyClass
{
    static void Main()
    {
        double xn, xk, x, S, Y, f, h;
        int n, N, i;
        CommonTools.ReadNumber<double>("Введите начальное значение: ",out xn);
        CommonTools.ReadNumber<double>("Введите конечное значение: ", out xk);
        
        h = (xk - xn) / 10;
        for (x = xn; x <= xk; x += h)
            Console.WriteLine("При x = {0:f1}, COS(x) = {1:f3}, C(x) = {2:f3}",
                x, Math.Cos(x), CosAsRow(x));

        
    }

    static double CosAsRow(double x)
    {

        int N = 8;
        double ret = 0;
        for (int n = 0; n < N; n++)
        {
            int f = 1;
            for (int i = 1; i <= 2 * n; i++) //Вычисление
            { f = f * i; } //факториала (2*n)!
            ret += Math.Pow(-1, n) * +Math.Pow(x * x, n) / f;
        }
        return ret;
    }


}
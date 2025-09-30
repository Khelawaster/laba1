using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba1._4
{
    public static class ArrayTools
    {
        public const string Separator = "=======================";
        public static int[,] GetArray(int rows, int columns, int max)
        {
            var rnd = new Random();
            var ret = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                    ret[i, j] = rnd.Next(max);
            }
            return ret;
        }
        public static void WriteArray(int[,] array)
        {
            for (int r = 0; r < array.GetLength(0); r++)
            {
                for (int c = 0; c < array.GetLength(1); c++)
                    Console.Write("{0:D3} ", array[r, c]);
                Console.WriteLine();
            }
            Console.WriteLine(Separator);
        }
        public static int[,] SwapRowsSafe(int[,] array)
        {
            int rows = array.GetLength(0); int columns = array.GetLength(1);
            int max = int.MinValue; int min = int.MaxValue;
            int minRow = -1, maxRow = -1;
            var order = Enumerable.Range(0, rows).ToArray();
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                {
                    if (array[r, c] < min)
                    {
                        min = array[r, c];
                        minRow = r;
                    }
                    if (array[r, c] > max)
                    {
                        max = array[r, c];
                        maxRow = r;
                    }
                }
            Console.WriteLine($"Наибольшее значение {max}, строка {maxRow}");
            Console.WriteLine($"Наименьшее значение {min}, строка {minRow}");
            Console.WriteLine(Separator);
            for (int i = 0; i < rows; i++)
            {
                if (order[i] == minRow)
                { order[i] = maxRow; continue; }
                if (order[i] == maxRow)
                { order[i] = minRow; continue; }
            }
            var ret = new int[rows, columns];
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < columns; c++)
                    ret[r, c] = array[order[r], c];
            return ret;
        }
    }
}

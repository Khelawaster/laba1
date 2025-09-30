using Common;
using System.Collections.Generic;
namespace laba1._4
{
    internal class Program
    {
        public const string Separator = "=======================";
        static void Main(string[] args)
        {
            var original = ArrayTools.GetArray(
                ReadNumber("Rows"),
                ReadNumber("Columns"),
                ReadNumber("Max data value"));
            ArrayTools.WriteArray(original);
            ArrayTools.WriteArray(ArrayTools.SwapRowsSafe(original));
            Console.ReadKey();
        }
        public static int ReadNumber(string promt)
        {
            Console.WriteLine(promt);
            return int.Parse(Console.ReadLine());
        }
    }

    
    
}

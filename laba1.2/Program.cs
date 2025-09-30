namespace laba1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double d; 
            Common.CommonTools.ReadNumber<Double>("Введите длину в сантиметрах: ",out d);
            var i = d / 2.54;
            int f = (int) i / 12;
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
    }
}

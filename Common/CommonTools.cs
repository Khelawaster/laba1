using System.Text;

namespace Common
{
    public static class CommonTools
    {
        static public bool ReadNumber<T>(string text, out T result)
        {
            int X = Console.CursorLeft;
            int Y = Console.CursorTop;

            Console.Write(text);

            StringBuilder sb = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            do
            {
                keyInfo = Console.ReadKey(true);
                char keyChar = keyInfo.KeyChar;

                switch (keyInfo.Key)
                {
                    case ConsoleKey.OemMinus: //Символ "минус" (Проверка, что он является первым символом?)
                        if (sb.Length == 0)
                            sb.Append(keyChar);
                        break;

                    case ConsoleKey.Backspace: // Символ "Забой" последнего символа
                        if (sb.Length != 0)
                            sb.Remove(sb.Length - 1, 1);
                        break;

                    case ConsoleKey.OemComma: // Символ ","
                        sb.Append(keyChar);
                        break;

                    case ConsoleKey.Escape: // Символ "ESC" - отказ от ввода
                        sb.Clear();
                        break;

                    default:
                        if (Char.IsDigit(keyChar))  //Символ является цифрой
                            sb.Append(keyChar);
                        break;
                }

                Console.CursorLeft = X;
                Console.CursorTop = Y;
                Console.Write("{0} {1} ", text, sb.ToString());
            } while ((keyInfo.Key != ConsoleKey.Enter) && (keyInfo.Key != ConsoleKey.Escape));


            Console.WriteLine();
            result = default(T);
            if (sb.Length == 0)
                return false;
            result = (T)Convert.ChangeType(sb.ToString(), typeof(T));
            return true;
        }
    }
}

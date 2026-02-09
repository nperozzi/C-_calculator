using System.Globalization;
using System.Reflection.Emit;

namespace Calculator
{
    class Program
    {
        static void Main()
        {
            char[] symbols = {'+', '-', '*', '/'};

            Console.WriteLine("Enter a calculation: ");
            string? input_str = Console.ReadLine();     //? Indicates that the value can be null

            // Disaggregation the numbers and the calculation
            char symbol = Find_symbol(symbols, input_str);
            int num_1 = Find_num_1(input_str);
            int num_2 = Find_num_2(input_str, symbol);

            double result = 0;
            switch (symbol)
            {
                case '+':
                    result = num_1 + num_2;
                break;

                case '-':
                    result = num_1 - num_2;
                break;                

                case '*':
                    result = num_1 * num_2;
                break;
                case '/':
                    result = num_1 / num_2;
                break;
                default:
                    Console.WriteLine("Invalid symbol.");
                break;
            }

            Console.WriteLine($"{num_1} {symbol} {num_2} = {result}");

        }

        static char Find_symbol(char[] symbols, string input_str)
        {
            foreach (char i in symbols)
            {
                if(input_str.Contains(i))
                {
                    return i;
                }
            }
            return 'Z';
        }

        static int Find_num_1(string input_str)
        {
            int num = 0;
            int i = 0;
            while ( i < input_str.Length && char.IsDigit(input_str[i]) )
            {
                num = num * 10 + (input_str[i] - '0');
                i++;
            }
            return num;
        }

        static int Find_num_2(string input_str, char symbol)
        {
            //Find symbol position
            int symbol_index = input_str.IndexOf(symbol);

            int num = 0;
            int i = symbol_index;

            //Skip non-digits:
            while (i < input_str.Length && !char.IsDigit(input_str[i]))
                i++;

            while ( i < input_str.Length && char.IsDigit(input_str[i]) )
            {
                num = num * 10 + (input_str[i] - '0');
                i++;
            }
            return num;
            
        }
    }
}




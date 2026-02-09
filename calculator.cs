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

            if(!Try_Parse_Expression(input_str, symbols, out int num_1, out int num_2, out char symbol, out string error))
            {
                Console.WriteLine($"Error: {error}");
                return;
            }

            // Disaggregation the numbers and the calculation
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

        static bool Try_Parse_Expression(string? input_str,
                                        char[] symbols,
                                        out int num_1,
                                        out int num_2,
                                        out char symbol,
                                        out string error)
        {
            num_1 = 0;
            num_2 = 0;
            symbol = '\0';
            error = "";

            if (string.IsNullOrWhiteSpace(input_str))
            {
                error = "Input is empty.";
                return false;
            }

            if (!Try_Find_Symbol(symbols, input_str, out symbol))
            {
                error = "No valid operator found.";
                return false;
            }

            if (!Try_Find_num_1(input_str, out num_1))
            {
                error = "There number to the left of the symbol is zero.";
                return false;
            }

            if (!Try_Find_num_2(input_str, symbol, out num_2))
            {
                error = "There number to the right of the symbol is zero.";
                return false;
            }

            return true;
        }

        static bool Try_Find_Symbol(char[] symbols, string input_str, out char symbol)
        {
            foreach (char s in symbols)
            {
                if (input_str.Contains(s))
                {
                    symbol = s;
                    return true;
                }
            }

            symbol = '\0';
            return false;
        }

        static bool Try_Find_num_1(string input_str, out int num_1)
        {
            num_1 = 0;
            int i = 0;

            while ( i < input_str.Length && char.IsDigit(input_str[i]) )
            {
                num_1 = num_1 * 10 + (input_str[i] - '0');
                i++;
            }

            if(num_1 == 0)
            {
                return false;
            }

            return true;
        }

        static bool Try_Find_num_2(string input_str, char symbol, out int num_2)
        {
            //Find symbol position
            int symbol_index = input_str.IndexOf(symbol);

            num_2 = 0;
            int i = symbol_index;

            //Skip non-digits:
            while (i < input_str.Length && !char.IsDigit(input_str[i]))
                i++;

            while ( i < input_str.Length && char.IsDigit(input_str[i]) )
            {
                num_2 = num_2 * 10 + (input_str[i] - '0');
                i++;
            }

            if(num_2 == 0)
            {
                return false;
            }

            return true;
            
        }
    }
}




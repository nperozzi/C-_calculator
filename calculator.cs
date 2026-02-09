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
            Console.WriteLine(symbol);

            int num_1 = Find_num_1(input_str);
            Console.WriteLine(num_1);

            // num_2 = Find_num_2(input_str);


            // Switch-case
            switch (symbol)
            {
                case '+':
                break;
                case '-':
                break;                
                case '*':
                break;
                case '/':
                break;
            }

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

    }
}




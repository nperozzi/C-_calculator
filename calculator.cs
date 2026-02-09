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

            

            // Switch-case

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

    }
}




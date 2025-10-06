using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Task1_Calculator
{
    public static class ConsoleService
    {
        public static void Entry() {
            while (true)
            {
                double firstOperand = ReadDouble("Введите первое число > ");
                char mathOperator = ReadOperator("Введите математическую операцию (+, -, *, /) > ");
                double secondOperand = ReadDouble("Введите второе число > ");

                try
                {
                    double result = mathOperator switch
                    {
                        '+' => Calculator.Add(firstOperand, firstOperand),
                        '-' => Calculator.Substract(firstOperand, firstOperand),
                        '*' => Calculator.Multiply(firstOperand, firstOperand),
                        '/' => Calculator.Divide(firstOperand, firstOperand),
                        _ => throw new InvalidOperationException("Неверный оператор")
                    };

                    Console.WriteLine($"Ответ > {result}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }

                if (!Exit()) break;
            }
        }

        public static bool Exit()
        {
            Console.Write("Продолжить? (1-да, 2-нет) > ");
            string answer = Console.ReadLine();
            return answer == "1";
        }

        private static double ReadDouble(string message)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out double number))
            {
                return number;
            }
            else
            {
                Console.WriteLine("Ошибка. Введено не число.");
                return ReadDouble(message);
            }
        }

        private static char ReadOperator(string message)
        {
            Console.Write(message);
            var input = Console.ReadLine();
            if (input.Length == 1 && "+-*/".Contains(input))
                return input[0];

            Console.WriteLine("Ошибка. Введён неверный оператор.");
            return ReadOperator(message);
        }
    }
}

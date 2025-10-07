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
        public static void Entry()
        {
            while (true)
            {
                ProcessCalculation();
                if (!AskToContinue())
                    break;
            }
        }

        private static void ProcessCalculation()
        {
            double firstOperand = ReadDouble("Введите первое число > ");
            char mathOperator = ReadOperator("Введите математическую операцию (+, -, *, /) > ");
            double secondOperand = ReadDouble("Введите второе число > ");

            double result = CalculateResult(firstOperand, secondOperand, mathOperator);

            Console.WriteLine($"Ответ > {result}");
        }

        private static double CalculateResult(double firstOperand, double secondOperand, char mathOperator)
        {
            return mathOperator switch
            {
                '+' => Calculator.Add(firstOperand, secondOperand),
                '-' => Calculator.Substract(firstOperand, secondOperand),
                '*' => Calculator.Multiply(firstOperand, secondOperand),
                '/' => Calculator.Divide(firstOperand, secondOperand),
                _ => throw new InvalidOperationException("Неверный оператор")
            };
        }

        private static bool AskToContinue()
        {
            Console.Write("Продолжить? (1 - да, 2 - нет) > ");
            string? answer = Console.ReadLine();
            return answer == "1";
        }

        private static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out double number))
                    return number;

                Console.WriteLine("Ошибка. Введено не число.");
            }
        }

        private static char ReadOperator(string message)
        {
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();
                if (input.Length == 1 && "+-*/".Contains(input))
                    return input[0];

                Console.WriteLine("Ошибка. Введён неверный оператор.");
            }
        }

    }
}

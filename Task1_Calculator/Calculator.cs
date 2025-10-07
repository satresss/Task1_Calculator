using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_Calculator
{
    static public class Calculator
    {
        public static double Add(double firstOperand, double secondOperand) => firstOperand + secondOperand;
        public static double Substract(double firstOperand, double secondOperand) => firstOperand - secondOperand;
        public static double Multiply(double firstOperand, double secondOperand)=> firstOperand * secondOperand;
        public static double Divide(double firstOperand, double secondOperand)
        {
            if (secondOperand == 0.0) { 
                throw new DivideByZeroException("Деление на ноль невозможно");
            }
            return firstOperand / secondOperand;
        }
    }
}

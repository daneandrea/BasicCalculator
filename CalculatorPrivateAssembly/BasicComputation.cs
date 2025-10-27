using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorPrivateAssembly
{
    public class BasicComputation

    {
       
        public static float Addition(float a, float b)
        {
            float result = a + b;
            return result;
        }
        public static float Subraction(float a, float b)
        {
            float result = a - b;
            return result;
        }
        public static float Division(float a, float b)
        {
            float result = a / b;
            return result;
        }
        public static float Multiplication(float a, float b)
        {
            float result = a * b;
            return result;
        }
    }
}

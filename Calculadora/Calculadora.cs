using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    internal class Calculadora
    {
         private double x, y;
        private string operacion;
        public double X { get => x; set => x = value; }
        public double Y { get => y; set => y = value; }
        public string Operacion { get => operacion; set => operacion = value; }

        public double RealizarCalculo()
        {
            switch (operacion)
            {
                case "+":
                    return x + y;
                    case "-":
                        return x - y;
                    case "*":
                        return x * y;
                    case "/":
                        if (y != 0)
                        return x / y;

                    else
                        throw new DivideByZeroException("No se puede dividir por cero.");
                        case "%":
                            return (X*y)/100;
                default:
                    break;
            }
            return 0d;
        }
    }
}

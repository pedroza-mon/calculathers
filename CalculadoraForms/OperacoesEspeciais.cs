using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculadoraForms
{
    public class OperacoesEspeciais
    {
        public double CalcularSeno(double numeroespec)
        {
            return Math.Sin(numeroespec * Math.PI / 180);
        }

        public double CalcularCosseno(double numeroespec)
        {
            return Math.Cos(numeroespec * Math.PI / 180);
        }

        public double CalcularTangente(double numeroespec)
        {
            return Math.Tan(numeroespec * Math.PI / 180);
        }

        public long CalcularFatorial(int numeroespec)
        {
            if (numeroespec < 0)
                throw new ArgumentException("Fatorial não existe para números negativos!");

            long fatorial = 1;
            for (int i = 1; i <= numeroespec; i++)
            {
                fatorial *= i;
            }
            return fatorial;
        }

        public string CalcularBinario(int numeroespec)
        {
            if (numeroespec < 0)
                throw new ArgumentException("Conversão não suportada para números negativos!");

            return Convert.ToString(numeroespec, 2);
        }
    }
}


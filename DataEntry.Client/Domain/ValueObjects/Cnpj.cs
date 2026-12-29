using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DataEntry.Client.Domain.ValueObjects
{
    public class Cnpj
    {
        public string Valor { get; private set; }

        private Cnpj(string valor)
        {
            Valor = valor;
        }

        public static bool EhValido(string cnpj, bool permitirAlfanumerico)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                return false;

            var regex = permitirAlfanumerico
                ? "[^a-zA-Z0-9]"
                : "\\D";

            cnpj = Regex.Replace(cnpj, regex, "").ToUpper();

            if (cnpj.Length != 14)
                return false;

            if (Regex.IsMatch(cnpj, @"^([A-Z0-9])\1{13}$"))
                return false;

            return CalcularDigitos(cnpj, permitirAlfanumerico);
        }

        private static int CharToValor(char c, bool permitirAlfanumerico)
        {
            if (char.IsDigit(c))
                return c - '0';

            if (permitirAlfanumerico && char.IsLetter(c))
                return char.ToUpper(c) - 55; // A=10

            return -1;
        }

        private static bool CalcularDigitos(string cnpj, bool permitirAlfanumerico)
        {
            int[] peso1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] peso2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int dig1 = Calcular(cnpj, peso1, permitirAlfanumerico);
            int dig2 = Calcular(cnpj + dig1, peso2, permitirAlfanumerico);

            return cnpj.EndsWith($"{dig1}{dig2}");
        }

        private static int Calcular(string baseCnpj, int[] pesos, bool permitirAlfanumerico)
        {
            int soma = 0;

            for (int i = 0; i < pesos.Length; i++)
            {
                int valor = CharToValor(baseCnpj[i], permitirAlfanumerico);
                if (valor < 0) return -1;

                soma += valor * pesos[i];
            }

            int resto = soma % 11;
            return resto < 2 ? 0 : 11 - resto;
        }
    }
}

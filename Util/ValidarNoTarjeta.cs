using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelXperience.Util
{
    public class ValidarNoTarjeta
    {
        /// <summary>
        /// Valida un número de tarjeta de crédito o débito utilizando el algoritmo de Luhn
        /// </summary>
        /// <param name="cardNumber">Número de tarjeta a validar (como string)</param>
        /// <returns>True si el número de tarjeta es válido, False en caso contrario</returns>
        public static bool ValidateCardNumber(string cardNumber)
        {
            // Eliminar espacios en blanco y guiones
            cardNumber = cardNumber.Replace(" ", "").Replace("-", "");

            // Verificar que solo contenga dígitos
            if (!EsNumeroValido(cardNumber))
                return false;

            // Convertir a un array de dígitos
            int[] digits = new int[cardNumber.Length];
            for (int i = 0; i < cardNumber.Length; i++)
            {
                digits[i] = int.Parse(cardNumber[i].ToString());
            }

            // Aplicar el algoritmo de Luhn
            return ValidarAlgoritmoLuhn(digits);
        }

        /// <summary>
        /// Implementación del algoritmo de Luhn
        /// </summary>
        /// <param name="digits">Array de dígitos de la tarjeta</param>
        /// <returns>True si pasa la validación, False en caso contrario</returns>
        private static bool ValidarAlgoritmoLuhn(int[] digits)
        {
            // Comenzar desde el último dígito (dígito de verificación)
            bool esSegundoDigito = false;
            int suma = 0;

            // Recorrer los dígitos de derecha a izquierda
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int digito = digits[i];

                // Duplicar cada segundo dígito
                if (esSegundoDigito)
                {
                    digito *= 2;
                    // Si el doble del dígito es mayor a 9, sumar sus dígitos
                    if (digito > 9)
                    {
                        digito = digito - 9;
                    }
                }

                suma += digito;
                esSegundoDigito = !esSegundoDigito;
            }

            // La tarjeta es válida si la suma total es divisible por 10
            return (suma % 10 == 0);
        }

        /// <summary>
        /// Verifica que el número de tarjeta contenga solo dígitos
        /// </summary>
        /// <param name="cardNumber">Número de tarjeta a verificar</param>
        /// <returns>True si es un número válido, False en caso contrario</returns>
        private static bool EsNumeroValido(string cardNumber)
        {
            foreach (char c in cardNumber)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Controllers
{
    internal class SubtractionController
    {
        static int number1, number2;
        Random rnd = new Random();

        public SubtractionController() {
            number1 = rnd.Next(1, 1000);
            number2 = rnd.Next(1, 1000);
        }

        internal bool showSubtraction()
        {
            bool response;
            int maior, menor;
            if (number1 >= number2)
            {
                maior = number1;
                menor = number2;
            }
            else
            {
                maior = number2;
                menor = number1;
            }
            Console.WriteLine($"{maior} - {menor}\nInsira sua resposta: ");
            string userResponseS = Console.ReadLine();

            RecordController.gamesRecord.Add($"{number1} - {number2}");
            if (int.TryParse(userResponseS, out int userResponse))
            {
                return (maior - menor) == userResponse;
            }
            else
            {
                response = false;
            }

            return response;

        }
    }
}

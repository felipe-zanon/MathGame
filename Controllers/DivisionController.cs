using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Controllers
{
    internal class DivisionController
    {
        static int number1, number2;
        Random rnd = new Random();

        public DivisionController()
        {
            number1 = rnd.Next(1, 1000);
            number2 = rnd.Next(1, 1000);
        }

        internal void newNumbers()
        {
            number1 = rnd.Next(1, 1000);
            number2 = rnd.Next(1, 1000);
        }

        //Check if the rest of the division is equal to 0
        internal void numberChecker()
        {
            while(number1 % number2 != 0)
            {
                newNumbers();
            }


        }

        internal bool showDivision()
        {
            bool response;
   

            numberChecker();    
            
            Console.WriteLine($"{number1} / {number2}\nInsira sua resposta: ");
            string userResponseS = Console.ReadLine();


            RecordController.gamesRecord.Add($"{number1} / {number2}");
            if (int.TryParse(userResponseS, out int userResponse))
            {
                return (number1 / number2) == userResponse;
            }
            else
            {
                response = false;
            }

            return response;

        }
    }
}

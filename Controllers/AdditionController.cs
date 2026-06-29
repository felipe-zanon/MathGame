using Microsoft.VisualBasic;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace MathGame.Controllers
{
    internal class AdditionController
    {
        static int number1, number2;
        Random rnd = new Random();
        
        public AdditionController()
        {
            number1 = rnd.Next(1, 1000);
            number2 = rnd.Next(1, 1000);
        }

        internal bool showAdd()
        {
            bool response;
            Console.WriteLine($"{number1} + {number2}\nInsira sua resposta: ");
            string userResponseS = Console.ReadLine();

            RecordController.gamesRecord.Add($"{number1} + {number2}");
            if (int.TryParse(userResponseS, out int userResponse)) {
                return (number1 + number2) == userResponse;
            }
            else
            {
                return response = false; 
            }

            

        }

        

        
        



        

    }
}

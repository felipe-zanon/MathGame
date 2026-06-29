using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame.Controllers
{
    internal class RecordController
    {
        public static List<string> gamesRecord = new List<string>();

        public static void showRecordList()
        {
            Console.Clear();
            int index = 1;

            if (gamesRecord.Count == 0)
            {
                AnsiConsole.MarkupLine($"[red]You haven't played a single game yet![/]");

            }
            foreach (var game in gamesRecord) {
                Console.WriteLine($"Game {index}: {game}");
                index++;
            }

        }
    }
}

using MathGame.Controllers;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Text;

namespace MathGame
{
    internal class UserInterface
    {
        
        internal void mainMenu()
        {
            int questions = 1;
            int points = 0;
            while (questions <= 6)
            {
                Console.Clear();

                AnsiConsole.MarkupLine($"[cyan]You got {points} points\n[/]");
                Console.WriteLine($"Question {questions}");
                var operationChoice = AnsiConsole.Prompt(
                    new SelectionPrompt<Enums.Operations>()
                    .Title("What operation do you want do play with?")
                    .AddChoices(Enum.GetValues<Enums.Operations>()));

                switch (operationChoice)
                {
                    case Enums.Operations.Addition:
                        AdditionController ac = new AdditionController();
                        var addResponse = ac.showAdd();
                        if (addResponse)
                        {
                            AnsiConsole.MarkupLine("[green]Parabéns![/]");
                            points++;
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Errou![/]");
                        }

                        questions++;
                        AnsiConsole.MarkupLine("Press any key to continue: ");
                        Console.ReadKey();
                        break;

                    case Enums.Operations.Subtraction:
                        SubtractionController sc = new SubtractionController();
                        var subResponse = sc.showSubtraction();
                        if(subResponse)
                        {
                            AnsiConsole.MarkupLine("[green]Parabéns![/]");
                            points++;
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Errou![/]");
                        }

                        questions++;
                        AnsiConsole.MarkupLine("Press any key to continue: ");
                        Console.ReadKey();
                        break;

                    case Enums.Operations.Multiplicaton:
                        MultiplicatonController mc = new MultiplicatonController();
                        var multResponse = mc.showMultiplication();
                        if (multResponse)
                        {
                            AnsiConsole.MarkupLine("[green]Parabéns![/]");
                            points++;
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Errou![/]");
                        }

                        questions++;
                        AnsiConsole.MarkupLine("Press any key to continue: ");
                        Console.ReadKey();
                        break;

                    case Enums.Operations.Division:
                        DivisionController dc = new DivisionController();
                        var divResponse = dc.showDivision();
                        if (divResponse)
                        {
                            AnsiConsole.MarkupLine("[green]Parabéns![/]");
                            points++;
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]Errou![/]");
                        }

                        questions++;
                        AnsiConsole.MarkupLine("Press any key to continue: ");
                        Console.ReadKey();
                        break;

                    case Enums.Operations.Record:
                        RecordController.showRecordList();


                        AnsiConsole.MarkupLine("Press any key to continue: ");
                        Console.ReadKey();
                        break;


                }


            }

            Console.Clear();

            AnsiConsole.MarkupLine($"You had [cyan]{points} points![/]");

            AnsiConsole.MarkupLine("[red]Press any key to close the program:[/]");
            Console.ReadKey();

        }
    }
}

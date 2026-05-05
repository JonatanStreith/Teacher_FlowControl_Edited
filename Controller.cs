using System;
using System.Collections.Generic;
using System.Text;

namespace Ovn2_FlowControl
{
    public class Controller
    {

        public Controller()
        {

            bool running;

            do
            {
                WriteMenu();

                string? input = Console.ReadLine();

                running = MakeChoice(input);

            }
            while (running);


        }

        private bool MakeChoice(string? input)      //MakeChoice returns a boolean whether it should continue looping or not.
        {
            switch (input)
            {
                case "0":
                    return false;
                    Console.WriteLine("Programmet avslutas.");
                    break;

                case "1":
                    Actions.UngdomEllerPensionar();
                    break;

                case "2":
                    Actions.PrisForSallskap();
                    break;

                case "3":
                    Actions.UpprepaTioGanger();
                    break;

                case "4":
                    Actions.DetTredjeOrdet();
                    break;

                default:
                    Console.WriteLine("Felaktig input, välj 0-4.");
                    break;
            }

            return true;
        }

        private void WriteMenu()
        {
            Console.WriteLine("Välkommen till huvudmenyn.");
            Console.WriteLine("Skriv en siffra för att välja funktion.");
            Console.WriteLine("0 = Avsluta");
            Console.WriteLine("1 = Ungdom eller pensionär");
            Console.WriteLine("2 = Pris för sällskap");
            Console.WriteLine("3 = Upprepa tio gånger");
            Console.WriteLine("4 = Det tredje ordet");
            Console.Write("Ditt val: ");
        }
    }
}

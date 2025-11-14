namespace Test
{
    class Program
    {

        static bool playAgain = true;
        static int playerChoice;
        static int computerChoice;

        static Dictionary<int, string> choices = new Dictionary<int, string>();
        static Random rnd = new Random();


        static void Main(string[] args)
        {
            choices[1] = "Rock";
            choices[2] = "Paper";
            choices[3] = "Cissor";

            string result;
            string endChoice;

            // Boucle de gameuuplayyyeuuu
            while (playAgain == true)
            {
                // Intro RPC
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Choose your hand:");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("Rock = 1");
                Console.WriteLine("Paper = 2");
                Console.WriteLine("Scissor = 3");
                Console.ForegroundColor = ConsoleColor.White;

                // User choice
                bool success = Int32.TryParse(Console.ReadLine(), out playerChoice);
                Console.Clear();
                // Verify 
                if (!success)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Input error: invalid entry!");
                    Thread.Sleep(1500);
                    continue;
                } else if (playerChoice < 1 || playerChoice > 3)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Input error: out-of-bond number!");
                    Thread.Sleep(1500);
                    continue;
                }

                    // Post User choice
                    Console.WriteLine("You choose: " + ConvertChoice(playerChoice));
                Console.ForegroundColor = ConsoleColor.Gray;
                ComputerMath();
                Console.WriteLine("The computer has chosen: " + ConvertChoice(computerChoice));
                Console.WriteLine("");

                result = RPCLogic(playerChoice, computerChoice);
                if (result == "win")
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("The " + ConvertChoice(playerChoice) + " beat the " + ConvertChoice(computerChoice) + ". You win!");
                }
                else if (result == "loose")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("The " + ConvertChoice(playerChoice) + " doesn't beat the " + ConvertChoice(computerChoice) + ". You loose!");
                } else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("The player and the computer has choosen the same hand. It's a draw!");
                }

                Thread.Sleep(1500);

                // End of game
                Console.WriteLine("");
                Console.WriteLine("Would you like to continue? Y/N?");
                endChoice = Console.ReadLine().ToLower();
                if (endChoice == "y") continue;
                if (endChoice == "n") playAgain = false;
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Issou.");
                    Thread.Sleep(300);
                }

            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        // Pick from the dictionary to retrieve the string associated with the int
        static string ConvertChoice(int i) => choices[i];

        // Generates a random number to serve as a choice for the computer
        static void ComputerMath() => computerChoice = rnd.Next(1, 4);

        // Rock paper scissor logic
        static string RPCLogic(int playerChoice, int computerChoice)
        {
            if (playerChoice == computerChoice) return "draw";

            playerChoice += 1;

            if (playerChoice > 3) playerChoice = 1;
            if (playerChoice == computerChoice) return "loose";
            else return "win";
        }
    }
}
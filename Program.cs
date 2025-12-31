using System.Threading.Channels;

namespace Game_random_number
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            bool playAgain = true;
            int min = 1;
            int max = 100;
            int guess; //số người chơi đoán
            int guesses; //số lần đã đoán
            int number;
            string response;

            while (playAgain)
            {
                guess = 0;
                guesses = 0;
                number = random.Next(min, max + 1);
                response = "";

                while (guess != number)
                {
                    Console.WriteLine("Guess a number between " + min + "-" + max + ":");
                    guess = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Guess is: " + guess);


                    if (guess > number)
                    {
                        Console.WriteLine(guess + " is too high!");
                    }
                    else if (guess < number)
                    {
                        Console.WriteLine(guess + " is too low!");
                    }

                    guesses++;
                }
                Console.WriteLine("Number is: " + number);
                Console.WriteLine("YOU WIN!!!");
                Console.WriteLine("Guesses is: " + guesses);

                Console.WriteLine("Would you like to play again? (Y/N)");
                response = Console.ReadLine();
                response = response.ToUpper();

                if (response == "Y")
                {
                    playAgain = true;
                }
                else if (response == "N")
                {
                    playAgain = false;
                }
            }



            Console.WriteLine("Thanks for playing!");

            Console.ReadKey();
        }
    }
}

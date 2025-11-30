namespace Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("");

            PlayGame();
        }

        static void PlayGame()
        {
            int secretNumber = GenerateSecretNumber();

            int attempts = 0;

            bool isGuessed = false;

            Console.WriteLine("Я загадал число от 1 до 1000. Угадай!");

            while (!isGuessed)
            {
                attempts++;
                int playerGuess = GetPlayerGuess();

                if (playerGuess == secretNumber)
                {
                    isGuessed = true;
                    Console.WriteLine($"Поздравляю! Вы угадали за {attempts} попыток!");
                }
                else if (playerGuess < secretNumber)
                {
                    Console.WriteLine("Загаданное число БОЛЬШЕ");
                }
                else
                {
                    Console.WriteLine("Загаданное число МЕНЬШЕ");
                }
            }
        }

        static int GenerateSecretNumber()
        {
            Random random = new Random();

            return random.Next(1, 1000);
        }

        static int GetPlayerGuess()
        {
            while (true)
            {
                Console.Write("Введите вашу число от 1 до 1000: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int guess) && guess >= 1 && guess <= 1000)
                {
                    return guess;
                }

                Console.WriteLine("Ошибка! Введите число от 1 до 1000.");
            }
        }
    }
}

using System;

public class Game
{
    private WordService wordService = new WordService();

    public void Start()
    {
        string targetWord = wordService.GetRandomWord();
        int maxAttempts = 6;
        bool isGuessed = false;

        Console.WriteLine("Welcome to Wordle!");
        Console.WriteLine("Type 'hint' anytime for suggestions.");

        for (int i = 1; i <= maxAttempts; i++)
        {
            Console.Write($"\nAttempt {i}/6: ");
            string guess = Console.ReadLine()?.ToLower() ?? "";

            if (guess == "hint")
            {
                Console.Write("Enter your last guess: ");
                string lastGuess = Console.ReadLine()?.ToLower() ?? "";

                var hints = wordService.GetHintWords(lastGuess, targetWord);

                Console.WriteLine("💡 Suggestions:");
                foreach (var word in hints)
                    Console.WriteLine(word);

                i--;
                continue;
            }

            if (guess.Length != 5)
            {
                Console.WriteLine("Enter a valid 5-letter word.");
                i--;
                continue;
            }

            // if (!wordService.IsValidWord(guess))
            if (!wordService.IsValidGuess(guess))
            {
                Console.WriteLine("❌ Word not in list.");
                i--;
                continue;
            }

            // ✅ CALL METHOD HERE
            PrintResult(guess, targetWord);

            // if (guess == targetWord)
            // {
            //     Console.WriteLine(" You Won! 🎉 ");
            //     isGuessed = true;
            //     break;
            // }
            if (guess == targetWord)
            {
                Console.WriteLine(" You Won! 🎉 ");
                Console.WriteLine($"Word: {targetWord.ToUpper()}");
                Console.WriteLine($"Meaning: {wordService.GetMeaning(targetWord)}");

    isGuessed = true;
    break;
}

        }

        if (!isGuessed)
        {
            Console.WriteLine("\n You lost! :( ");
            Console.WriteLine($"Word: {targetWord.ToUpper()}");
            Console.WriteLine($"Meaning: {wordService.GetMeaning(targetWord)}");
        }
    }
    private void PrintResult(string guess, string target)
    {
        for (int i = 0; i < 5; i++)
        {
            if (guess[i] == target[i])
                Console.ForegroundColor = ConsoleColor.Green;

            else if (target.Contains(guess[i]))
                Console.ForegroundColor = ConsoleColor.Yellow;

            else
                Console.ForegroundColor = ConsoleColor.DarkGray;

            Console.Write(guess[i] + " ");
            Console.ResetColor();
        }
        Console.WriteLine();
    }
}
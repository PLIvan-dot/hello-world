using System;
using System.Threading.Tasks;

class Program
{
    static Random random = new Random();

    static async Task Main()
    {
        Console.WriteLine("Enter words (type 'exit' to quit):");

        while (true)
        {
            Console.Write("Word: ");
            string? word = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(word))
                continue;

            if (word.ToLower() == "exit")
                break;
            _ = ProcessWordAsync(word);
        }

        Console.WriteLine("Program finished.");
    }

    static async Task ProcessWordAsync(string word)
    {
        DateTime start = DateTime.Now;

        int attempts = await RandomlyRecreateAsync(word);

        DateTime end = DateTime.Now;
        TimeSpan elapsed = end - start;

        Console.WriteLine($"\nWord \"{word}\" recreated!");
        Console.WriteLine($"Attempts: {attempts}");
        Console.WriteLine($"Time elapsed: {elapsed.TotalSeconds:F2} seconds\n");
    }

    static int RandomlyRecreate(string word)
    {
        int attempts = 0;

        while (true)
        {
            attempts++;

            char[] generated = new char[word.Length];

            for (int i = 0; i < word.Length; i++)
            {
                generated[i] = (char)('a' + random.Next(26));
            }

            string result = new string(generated);

            if (result == word)
                return attempts;
        }
    }

    static Task<int> RandomlyRecreateAsync(string word)
    {
        return Task.Run(() => RandomlyRecreate(word));
    }
}
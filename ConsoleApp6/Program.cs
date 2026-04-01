using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static bool stopSearch = false;     
    static bool pauseSearch = false;    
    static int filesProcessed = 0;
    static int matchesFound = 0;
    static object lockObj = new object();

    static void Main()
    {
        Console.WriteLine("Пошук слова у файлах");
        Console.WriteLine("─────────────────────");
        Console.Write("Введіть шлях до директорії: ");
        string directory = Console.ReadLine();
        Console.Write("Введіть слово для пошуку: ");
        string word = Console.ReadLine();
        Console.WriteLine("\n[Пошук запущено...]");
        Thread searchThread = new Thread(() => SearchFiles(directory, word));
        searchThread.Start();

        while (true)
        {
            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.P)
                {
                    pauseSearch = true;
                    Console.WriteLine("Пошук призупинено (pause)");
                }
                else if (key == ConsoleKey.R)
                {
                    pauseSearch = false;
                    Console.WriteLine("Пошук продовжено (resume)");
                }
                else if (key == ConsoleKey.S)
                {
                    stopSearch = true;
                    Console.WriteLine("Пошук зупинено (stop)");
                    break;
                }
                else if (key == ConsoleKey.Escape)
                {
                    stopSearch = true;
                    Console.WriteLine("Вихід з програми...");
                    break;
                }
            }

            lock (lockObj)
            {
                Console.Write($"\rОброблено файлів: {filesProcessed} / ? | Знайдено входжень: {matchesFound}   ");
            }
            Thread.Sleep(500);
        }
        searchThread.Join();
        Console.WriteLine($"\nПошук завершено. Оброблено файлів: {filesProcessed}, входжень знайдено: {matchesFound}");
    }

    static void SearchFiles(string path, string word)
    {
        try
        {
            foreach (var file in Directory.GetFiles(path, "*.txt", SearchOption.AllDirectories))
            {
                if (stopSearch) break;

                while (pauseSearch && !stopSearch)
                {
                    Thread.Sleep(200);
                }

                int matchesInFile = 0;
                try
                {
                    string content = File.ReadAllText(file);
                    int index = 0;
                    while ((index = content.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
                    {
                        matchesInFile++;
                        index += word.Length;
                    }
                }
                catch
                {
                    continue;
                }

                lock (lockObj)
                {
                    filesProcessed++;
                    matchesFound += matchesInFile;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nПомилка при доступі до директорії: " + ex.Message);
        }
    }
}
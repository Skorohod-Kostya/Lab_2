using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace Lab_2_2
{
    class Program
    {
        static void Main(string[] args)
        {
            string firstFilePath = "firstFile.txt";
            if (!File.Exists(firstFilePath))
            {
                Console.WriteLine("Файл firstFile.txt не існує. Створіть його з переліком файлів.");
                return;
            }

            List<string> textFiles = File.ReadAllLines(firstFilePath).ToList();

            bool continueAnalysis = true;
            while (continueAnalysis)
            {
                Console.WriteLine("\nДоступні файли для аналізу:");
                for (int i = 0; i < textFiles.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {textFiles[i]}");
                }

                Console.Write("Оберіть файл (номер) або 'exit' для виходу: ");
                string input = Console.ReadLine();
                if (input.ToLower() == "exit")
                {
                    continueAnalysis = false;
                    break;
                }

                if (int.TryParse(input, out int choice) && choice > 0 && choice <= textFiles.Count)
                {
                    string selectedFile = textFiles[choice - 1];
                    if (!File.Exists(selectedFile))
                    {
                        Console.WriteLine($"Файл {selectedFile} не існує.");
                        continue;
                    }

                    string text = File.ReadAllText(selectedFile);
                    Dictionary<string, int> wordCount = AnalyzeWords(text);

                    string output = $"Статистика слів у файлі {selectedFile}:\n";
                    foreach (var kvp in wordCount.OrderByDescending(x => x.Value))
                    {
                        output += $"{kvp.Key}: {kvp.Value}\n";
                    }

                    Console.WriteLine(output);

                    Console.Write("Зберегти у файл stats.txt? (y/n): ");
                    if (Console.ReadLine().ToLower() == "y")
                    {
                        try
                        {
                            File.WriteAllText("stats.txt", output);
                            Console.WriteLine("Збережено у stats.txt");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Помилка: {ex.Message}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Невірний вибір.");
                }

                Console.Write("Продовжити аналіз? (y/n): ");
                continueAnalysis = Console.ReadLine().ToLower() == "y";
            }
        }

        static Dictionary<string, int> AnalyzeWords(string text)
        {
            text = Regex.Replace(text, @"[^\w\s]", " ").ToLower();
            string[] words = text.Split(new char[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> wordCount = new Dictionary<string, int>();
            foreach (string word in words)
            {
                if (!string.IsNullOrEmpty(word))
                {
                    if (wordCount.ContainsKey(word))
                        wordCount[word]++;
                    else
                        wordCount[word] = 1;
                }
            }
            return wordCount;
        }
    }
}
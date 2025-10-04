using System;
using System.Collections.Generic;
using System.IO;

namespace Lab_2_3
{
    class Program
    {
        private static PriorityQueue<PrintJob, int> printQueue = new PriorityQueue<PrintJob, int>(); // Пріоритет - ключ (менший = вищий)
        private static List<(string user, DateTime time)> printStats = new List<(string, DateTime)>();

        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== Симулятор черги принтера ===");
                Console.WriteLine("1. Додати завдання на друк");
                Console.WriteLine("2. Обробити наступне завдання");
                Console.WriteLine("3. Вивести поточну чергу");
                Console.WriteLine("4. Вивести статистику");
                Console.WriteLine("5. Вийти");
                Console.Write("Виберіть: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddPrintJob();
                        break;
                    case "2":
                        ProcessPrintJob();
                        break;
                    case "3":
                        DisplayQueue();
                        break;
                    case "4":
                        DisplayStats();
                        break;
                    case "5":
                        running = false;
                        break;
                }
            }
        }

        static void AddPrintJob()
        {
            Console.Write("Ім'я користувача: ");
            string user = Console.ReadLine();
            Console.Write("Назва документа: ");
            string doc = Console.ReadLine();
            Console.Write("Пріоритет (1-10, менший = вищий): ");
            if (int.TryParse(Console.ReadLine(), out int priority) && priority >= 1 && priority <= 10)
            {
                var job = new PrintJob(user, doc, priority);
                printQueue.Enqueue(job, priority);
                Console.WriteLine("Завдання додано!");
            }
            else
            {
                Console.WriteLine("Невірний пріоритет.");
            }
        }

        static void ProcessPrintJob()
        {
            if (printQueue.Count == 0)
            {
                Console.WriteLine("Черга порожня.");
                return;
            }

            printQueue.TryDequeue(out PrintJob job, out _);
            DateTime now = DateTime.Now;
            printStats.Add((job.User, now));
            Console.WriteLine($"Оброблено: {job}");
        }

        static void DisplayQueue()
        {
            if (printQueue.Count == 0)
            {
                Console.WriteLine("Черга порожня.");
                return;
            }

            Console.WriteLine("Поточна черга (за пріоритетом):");
            var tempList = new List<PrintJob>();
            while (printQueue.TryDequeue(out PrintJob job, out int prio))
            {
                tempList.Add(job);
                printQueue.Enqueue(job, prio); 
            }
            foreach (var job in tempList.OrderBy(j => j.Priority))
            {
                Console.WriteLine($"- {job}");
            }
        }

        static void DisplayStats()
        {
            if (printStats.Count == 0)
            {
                Console.WriteLine("Статистика порожня.");
                return;
            }

            string output = "Статистика друку:\n";
            foreach (var stat in printStats)
            {
                output += $"Користувач: {stat.user}, Час: {stat.time:dd.MM.yyyy HH:mm:ss}\n";
            }

            Console.WriteLine(output);

            Console.Write("Зберегти у stats.txt? (y/n): ");
            if (Console.ReadLine().ToLower() == "y")
            {
                try
                {
                    File.WriteAllText("print_stats.txt", output);
                    Console.WriteLine("Збережено у print_stats.txt");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }
    }
}
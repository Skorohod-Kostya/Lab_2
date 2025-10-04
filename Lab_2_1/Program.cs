using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab_2_1
{
    class Program
    {
        private static List<Record> records = new List<Record>();

        static void Main(string[] args)
        {
            records.Add(new Record("Іван Петренко", "044-123-45-67", "044-987-65-43", "067-123-45-67", new DateTime(1990, 5, 15)));
            records.Add(new Record("Марія Коваленко", "044-234-56-78", "044-876-54-32", "050-234-56-78", new DateTime(1985, 12, 3)));
            records.Add(new Record("Олег Сидоренко", "044-345-67-89", "044-765-43-21", "063-345-67-89", new DateTime(1992, 8, 22)));
            records.Add(new Record("Анна Іваненко", "044-456-78-90", "044-654-32-10", "067-456-78-90", new DateTime(1988, 3, 10)));
            records.Add(new Record("Петро Грищенко", "044-567-89-01", "044-543-21-09", "095-567-89-01", new DateTime(1995, 11, 30)));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Додати запис");
                Console.WriteLine("2. Видалити запис");
                Console.WriteLine("3. Редагувати запис");
                Console.WriteLine("4. Вивести всі записи");
                Console.WriteLine("5. Виконати запит (група за мобільним оператором)");
                Console.WriteLine("6. Вийти");
                Console.Write("Виберіть опцію: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddRecord();
                        break;
                    case "2":
                        RemoveRecord();
                        break;
                    case "3":
                        EditRecord();
                        break;
                    case "4":
                        DisplayAllRecords();
                        break;
                    case "5":
                        PerformQuery();
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }

        static void AddRecord()
        {
            Console.Write("Введіть ПІБ: ");
            string fullName = Console.ReadLine();
            Console.Write("Введіть домашній телефон: ");
            string homePhone = Console.ReadLine();
            Console.Write("Введіть робочий телефон: ");
            string workPhone = Console.ReadLine();
            Console.Write("Введіть мобільний телефон: ");
            string mobilePhone = Console.ReadLine();
            Console.Write("Введіть день народження (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out DateTime birthday))
            {
                records.Add(new Record(fullName, homePhone, workPhone, mobilePhone, birthday));
                Console.WriteLine("Запис додано!");
            }
            else
            {
                Console.WriteLine("Невірний формат дати!");
            }
        }

        static void RemoveRecord()
        {
            DisplayAllRecords();
            if (records.Count == 0) return;

            Console.Write("Введіть індекс для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < records.Count)
            {
                records.RemoveAt(index);
                Console.WriteLine("Запис видалено!");
            }
            else
            {
                Console.WriteLine("Невірний індекс!");
            }
        }

        static void EditRecord()
        {
            DisplayAllRecords();
            if (records.Count == 0) return;

            Console.Write("Введіть індекс для редагування: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index < records.Count)
            {
                var record = records[index];
                Console.Write("Введіть нове ПІБ (поточне: " + record.FullName + "): ");
                record.FullName = Console.ReadLine() ?? record.FullName;
                Console.Write("Введіть новий домашній телефон (поточний: " + record.HomePhone + "): ");
                record.HomePhone = Console.ReadLine() ?? record.HomePhone;
                Console.Write("Введіть новий робочий телефон (поточний: " + record.WorkPhone + "): ");
                record.WorkPhone = Console.ReadLine() ?? record.WorkPhone;
                Console.Write("Введіть новий мобільний телефон (поточний: " + record.MobilePhone + "): ");
                record.MobilePhone = Console.ReadLine() ?? record.MobilePhone;
                Console.Write("Введіть новий день народження (yyyy-MM-dd, поточний: " + record.Birthday.ToString("yyyy-MM-dd") + "): ");
                if (DateTime.TryParse(Console.ReadLine(), out DateTime newBirthday))
                {
                    record.Birthday = newBirthday;
                }
                Console.WriteLine("Запис оновлено!");
            }
            else
            {
                Console.WriteLine("Невірний індекс!");
            }
        }

        static void DisplayAllRecords()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            Console.WriteLine("\nВсі записи:");
            for (int i = 0; i < records.Count; i++)
            {
                Console.WriteLine($"{i}: {records[i]}");
            }
        }

        static void PerformQuery()
        {
            if (records.Count == 0)
            {
                Console.WriteLine("Список порожній!");
                return;
            }

            var groups = records.GroupBy(r => r.GetMobileOperator())
                                .Where(g => g.Key != "Невідомо")
                                .ToDictionary(g => g.Key, g => g.ToList());

            string output = "Запит: Люди з одним мобільним оператором\n\n";

            foreach (var group in groups)
            {
                output += $"Оператор: {group.Key}\n";
                foreach (var record in group.Value)
                {
                    output += $"- {record}\n";
                }
                output += "\n";
            }

            Console.WriteLine(output);

            try
            {
                File.WriteAllText("query_result.txt", output);
                Console.WriteLine("Результат збережено у файл query_result.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка запису у файл: {ex.Message}");
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TaskPlanner
{
    class Program
    {
        static string fileName = "tasks.json";

        static void Main()
        {
            List<TaskItem> tasks = LoadTasks();

            Console.WriteLine("Планировщик задач");
            Console.WriteLine("Введите команду (help — список команд)");

            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    continue;

                string command = input.ToLower();

                switch (command)
                {
                    case "add":
                        AddTask(tasks);
                        break;

                    case "list":
                        ShowTasks(tasks);
                        break;

                    case "done":
                        MarkDone(tasks);
                        break;

                    case "delete":
                        DeleteTask(tasks);
                        break;

                    case "help":
                        ShowHelp();
                        break;

                    case "exit":
                        SaveTasks(tasks);
                        Console.WriteLine("Выход из программы.");
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда. Введите help.");
                        break;
                }
            }
        }


        static void AddTask(List<TaskItem> tasks)
        {
            Console.Write("Введите описание задачи: ");
            string? title = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Описание не может быть пустым");
                return;
            }

            int id = tasks.Count == 0 ? 1 : tasks[^1].Id + 1;

            tasks.Add(new TaskItem
            {
                Id = id,
                Title = title,
                IsDone = false
            });

            SaveTasks(tasks);
            Console.WriteLine("Задача добавлена");
        }

        static void ShowTasks(List<TaskItem> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст");
                return;
            }

            foreach (var task in tasks)
            {
                string status = task.IsDone ? "[✔]" : "[ ]";
                Console.WriteLine($"{task.Id}. {status} {task.Title}");
            }
        }

        static void MarkDone(List<TaskItem> tasks)
        {
            Console.Write("Введите ID задачи: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            TaskItem? task = tasks.Find(t => t.Id == id);

            if (task == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            task.IsDone = true;
            SaveTasks(tasks);
            Console.WriteLine("Задача отмечена выполненной");
        }

        static void DeleteTask(List<TaskItem> tasks)
        {
            Console.Write("Введите ID задачи для удаления: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некорректный ID");
                return;
            }

            TaskItem? task = tasks.Find(t => t.Id == id);

            if (task == null)
            {
                Console.WriteLine("Задача не найдена");
                return;
            }

            tasks.Remove(task);
            SaveTasks(tasks);
            Console.WriteLine("Задача удалена");
        }

        static void ShowHelp()
        {
            Console.WriteLine("Команды:");
            Console.WriteLine(" add     - добавить задачу");
            Console.WriteLine(" list    - показать задачи");
            Console.WriteLine(" done    - отметить задачу выполненной");
            Console.WriteLine(" delete  - удалить задачу");
            Console.WriteLine(" help    - помощь");
            Console.WriteLine(" exit    - выход");
        }


        static List<TaskItem> LoadTasks()
        {
            if (!File.Exists(fileName))
                return new List<TaskItem>();

            string json = File.ReadAllText(fileName);
            return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
        }

        static void SaveTasks(List<TaskItem> tasks)
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(fileName, json);
        }
    }
}

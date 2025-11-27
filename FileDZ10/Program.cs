using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using FileDZ10.Classes;

namespace FileDZ10
{
    class Program
    {
        private const string StudentsFile = @"C:\\Users\\Рафаэль\\source\\repos\\DZ10\\FileDZ10\\students.txt";
        private const string EventsFile = "events.log";

        static List<Student> LoadStudents()
        {
            var students = new List<Student>();

            if (!File.Exists(StudentsFile))
            {
                Console.WriteLine("Файл students.txt не найден. Создайте его и добавьте студентов (формат: Имя,Группа).");
                return students;
            }

            try
            {
                foreach (var line in File.ReadLines(StudentsFile, Encoding.UTF8))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var parts = line.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length >= 2)
                    {
                        students.Add(new Student(parts[0].Trim(), parts[1].Trim()));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения файла students.txt: {ex.Message}");
            }

            return students;
        }

        static void SaveEvent(Event eventData)
        {
            try
            {
                File.AppendAllText(EventsFile, eventData.ToString() + Environment.NewLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в файл events.log: {ex.Message}");
            }
        }

        static void RunEventDraw(List<Student> students)
        {
            Console.Write("Название мероприятия: ");
            string title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Название мероприятия не может быть пустым.");
                return;
            }

            Console.Write("Дата мероприятия (дд.мм.гггг): ");
            string dateInput = Console.ReadLine();
            DateTime date;
            if (!DateTime.TryParse(dateInput, out date))
            {
                Console.WriteLine("Неверный формат даты. Используйте дд.мм.гггг.");
                return;
            }

            var required = new Dictionary<string, int>();
            Console.WriteLine("Укажите количество участников от каждой группы (введите 'готово' для завершения):");

            while (true)
            {
                Console.Write("Группа: ");
                string group = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(group) || group.ToLower() == "готово") break;

                Console.Write("Количество: ");
                string countInput = Console.ReadLine();
                if (!int.TryParse(countInput, out int count) || count <= 0)
                {
                    Console.WriteLine("Введите положительное число.");
                    continue;
                }
                required[group] = count;
            }

            if (required.Count < 2)
            {
                Console.WriteLine("Необходимо минимум 2 группы!");
                return;
            }

            var eventData = new Event(title, date, required);

            // Желающие участвовать
            Console.WriteLine("Введите имена желающих участвовать (введите 'готово' для завершения):");
            while (true)
            {
                string name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name) || name.ToLower() == "готово") break;

                var student = students.FirstOrDefault(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (student != null && required.ContainsKey(student.Group))
                {
                    int currentCount = eventData.Participants.Count(p => p.Group == student.Group);
                    if (currentCount < required[student.Group])
                    {
                        eventData.Participants.Add(student);
                        Console.WriteLine($"{name} добавлен.");
                    }
                    else
                    {
                        Console.WriteLine($"В группе {student.Group} уже достаточно участников.");
                    }
                }
                else
                {
                    Console.WriteLine($"Студент {name} не найден или группа не соответствует требованиям.");
                }
            }

            // Розыгрыш оставшихся мест
            int remainingSlots = required.Sum(kvp => kvp.Value) - eventData.Participants.Count;
            if (remainingSlots > 0)
            {
                var eligibleStudents = students
                    .Where(s => required.ContainsKey(s.Group) &&
                               !eventData.Participants.Any(p => p.Name.Equals(s.Name, StringComparison.OrdinalIgnoreCase)) &&
                               eventData.Participants.Count(p => p.Group == s.Group) < required[s.Group])
                    .OrderBy(s => s.MissedEvents)
                    .ToList();

                if (eligibleStudents.Count >= remainingSlots)
                {
                    var selected = eligibleStudents.Take(remainingSlots).ToList();
                    eventData.Participants.AddRange(selected);
                    Console.WriteLine($"Выбраны следующие студенты: {string.Join(", ", selected)}");
                }
                else
                {
                    Console.WriteLine("Недостаточно подходящих студентов для заполнения всех мест.");
                }
            }

            // Обновление счётчика пропусков
            foreach (var student in students)
            {
                if (!eventData.Participants.Any(p => p.Name.Equals(student.Name, StringComparison.OrdinalIgnoreCase)))
                    student.MissedEvents++;
                else
                    student.MissedEvents = 0;
            }

            SaveEvent(eventData);
            Console.WriteLine("Мероприятие записано в файл events.log.");
        }

        static void Main()
            //Задание 2
        {
            List<Person> people = new List<Person>
        {
            new Person("Алексей", "сериалы", "Ура! Наконец-то вышел новый сезон моего любимого сериала!"),
            new Person("Мария", "концерты", "Вау! Я так ждала этот концерт, обязательно пойду!"),
            new Person("Дмитрий", "выставки", "Замечательно! Давно хотел посетить эту выставку.")
        };
            // Список доступных событий (можно расширять)
            List<string> events = new List<string> { "сериалы", "концерты", "выставки", "спортивные матчи", "театральные постановки" };
            Console.WriteLine("Доступные события:");
            foreach (var eventItem in events)
            {
                Console.WriteLine("- " + eventItem);
            }
            Console.WriteLine("\nВведите название события:");
            string userInput = Console.ReadLine();
            bool eventFound = false;
            // Проверяем, есть ли совпадение с хобби кого-либо из списка
            foreach (var person in people)
            {
                if (person.CheckEvent(userInput))
                {
                    eventFound = true;
                }
            }
            // Если событие не совпало ни с одним хобби
            if (!eventFound)
            {
                Console.WriteLine("Никто не заинтересовался этим событием.");
            }

            //Задание 1
            var students = LoadStudents();
            if (!students.Any())
            {
                Console.WriteLine("Нет данных о студентах. Завершение работы.");
                return;
            }

            while (true)
            {
                Console.WriteLine("\n1. Создать мероприятие");
                Console.WriteLine("2. Выйти");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        RunEventDraw(students);
                        break;
                    case "2":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Введите 1 или 2.");
                        break;
                }
            }
        }
    }
}
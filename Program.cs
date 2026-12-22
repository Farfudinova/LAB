class Program
{
    private const int InitialCapacity = 2;
    private const int CapacityMultiplier = 2;
    private const string DateFormat = "dd.MM.yyyy";


    private const string HelpCommand = "help";
    private const string ProfileCommand = "profile";
    private const string ViewCommand = "view";
    private const string ExitCommand = "exit";
    private const string AddPrefix = "add ";
    private const string DonePrefix = "done ";
    private const string DeletePrefix = "delete ";
    private const string UpdatePrefix = "update ";
    private const char Quote = '"';

    static void Main()
    {
        Console.WriteLine("Работу выполнила Фарфуднова Екатерина");

        Console.Write("Введите имя: ");
        string firstName = Console.ReadLine() ?? string.Empty;

        Console.Write("Введите фамилию: ");
        string lastName = Console.ReadLine() ?? string.Empty;

        int birthYear = ReadBirthYear();
        int age = DateTime.Now.Year - birthYear;

        Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");
        Console.WriteLine("Введите help, чтобы увидеть список команд");

        string[] todos = new string[InitialCapacity];
        bool[] statuses = new bool[InitialCapacity];
        DateTime[] dates = new DateTime[InitialCapacity];
        int taskCount = 0;

        while (true)
        {
            Console.Write("> ");
            string input = (Console.ReadLine() ?? string.Empty).Trim();

            if (input.Length == 0)
            {
                continue;
            }
            else if (input == HelpCommand)
            {
                PrintHelp();
            }
            else if (input == ViewCommand)
            {
                PrintTasks(todos, statuses, dates, taskCount);
            }
            else if (input == ExitCommand)
            {
                break;
            }
            else if (input == ProfileCommand)
            {
                PrintProfile(firstName, lastName, birthYear, age);
            }
            else if (input.StartsWith(AddPrefix))
            {
                AddTask(input, ref todos, ref taskCount);
            }
            else if (input.StartsWith(DonePrefix))
            {
                CompleteTask(input, statuses, dates, taskCount);
            }
            else if (input.StartsWith(DeletePrefix))
            {
                DeleteTask(input, ref todos, ref statuses, ref dates, ref taskCount);
            }
            else if (input.StartsWith(UpdatePrefix))
            {
                UpdateTask(input, todos, dates, taskCount);
            }
            else
            {
                Console.WriteLine("Неизвестная команда. Введите help");
            }
        }
    }

    static int ReadBirthYear()
    {
        int birthYear;
        Console.Write("Введите год рождения: ");

        while (!int.TryParse(Console.ReadLine(), out birthYear))
        {
            Console.Write("Год рождения должен быть числом. Попробуйте ещё раз: ");
        }

        return birthYear;
    }

    static void PrintHelp()
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("view - показать все задачи");
        Console.WriteLine("done <номер> - отметить задачу выполненной");
        Console.WriteLine("delete <номер> - удалить задачу");
        Console.WriteLine("update <номер> \"новый текст\" - изменить текст задачи");
        Console.WriteLine("exit - выход");
    }

    static void PrintProfile(string firstName, string lastName, int birthYear, int age)
    {
        Console.WriteLine($"{firstName} {lastName}, год рождения {birthYear}, возраст {age}");
    }

    static void AddTask(
        string input,
        ref string[] todos,
        ref bool[] statuses,
        ref DateTime[] dates,
        ref int taskCount)
    {
        string taskText = GetQuotedText(input);
        if (string.IsNullOrWhiteSpace(taskText))
        {
            Console.WriteLine("Формат: add \"текст задачи\"");
            return;
        }

        EnsureCapacity(ref todos, ref statuses, ref dates, taskCount);

        todos[taskCount] = taskText;
        statuses[taskCount] = false;
        dates[taskCount] = DateTime.Now;
        taskCount++;

        Console.WriteLine("Задача добавлена");
    }

static void PrintTasks(string[] todos, bool[] statuses, DateTime[] dates, int taskCount)
    {
        if (taskCount == 0)
        {
            Console.WriteLine("Список задач пуст");
            return;
        }

        for (int i = 0; i < taskCount; i++)
        {
            string statusText = statuses[i] ? "сделано" : "не сделано";
            Console.WriteLine($"{i + 1} {todos[i]} {statusText} {dates[i].ToString(DateFormat)}");
        }
    }

    static void DeleteTask(
        string input,
        ref string[] todos,
        ref bool[] statuses,
        ref DateTime[] dates,
        ref int taskCount)
    {
        string indexText = input.Substring(DeletePrefix.Length).Trim();
        if (!TryGetTaskIndex(indexText, taskCount, out int index))
        {
            Console.WriteLine("Неверный номер задачи");
            return;
        }

        for (int i = index; i < taskCount - 1; i++)
        {
            todos[i] = todos[i + 1];
            statuses[i] = statuses[i + 1];
            dates[i] = dates[i + 1];
        }

        taskCount--;
        todos[taskCount] = string.Empty;
        statuses[taskCount] = false;
        dates[taskCount] = default;

        Console.WriteLine("Задача удалена");
    }
    static void UpdateTask(string input, string[] todos, DateTime[] dates, int taskCount)
    {
        string[] parts = input.Split(Quote);
        if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[1]))
        {
            Console.WriteLine("Формат: update <номер> \"новый текст\"");
            return;
        }

        string indexText = parts[0].Substring(UpdatePrefix.Length).Trim();
        if (!TryGetTaskIndex(indexText, taskCount, out int index))
        {
            Console.WriteLine("Неверный номер задачи");
            return;
        }

        todos[index] = parts[1];
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача обновлена");
    }

    static void CompleteTask(string input, bool[] statuses, DateTime[] dates, int taskCount)
    {
        string indexText = input.Substring(DonePrefix.Length).Trim();
        if (!TryGetTaskIndex(indexText, taskCount, out int index))
        {
            Console.WriteLine("Неверный номер задачи");
            return;
        }

        statuses[index] = true;
        dates[index] = DateTime.Now;

        Console.WriteLine("Задача выполнена");
    }

    static void EnsureCapacity(
        ref string[] todos,
        ref bool[] statuses,
        ref DateTime[] dates,
        int taskCount)
    {
        if (taskCount < todos.Length)
        {
            return;
        }

        int newCapacity = todos.Length * CapacityMultiplier;
        Array.Resize(ref todos, newCapacity);
        Array.Resize(ref statuses, newCapacity);
        Array.Resize(ref dates, newCapacity);
    }
    static string GetQuotedText(string input)
    {
        string[] parts = input.Split(Quote);
        return parts.Length > 1 ? parts[1] : string.Empty;
    }
    static bool TryGetTaskIndex(string text, int taskCount, out int index)
    {
        index = -1;

        if (!int.TryParse(text, out int number))
        {
            return false;
        }

        if (number < 1 || number > taskCount)
        {
            return false;
        }

        index = number - 1;
        return true;
    }
}
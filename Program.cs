Console.WriteLine("Работу выполнила Фарфудинова Екатерина");

Console.Write("Введите имя: ");
string firstName = Console.ReadLine();
Console.Write("Введите фамилию: ");
string lastName = Console.ReadLine();
Console.Write("Введите год рождения: ");
int birthYear = int.Parse(Console.ReadLine());
int age = DateTime.Now.Year - birthYear;

Console.WriteLine($"Добавлен пользователь {firstName} {lastName}, возраст - {age}");

Console.WriteLine("Введите help, чтобы увидеть список команд");
string[] todos = new string[2];
int todoCount = 0;
while (true)
{
    Console.Write("> ");
    string input = Console.ReadLine();

    if (input == "help")
    {
        Console.WriteLine("help - список команд");
        Console.WriteLine("profile - данные пользователя");
        Console.WriteLine("add \"текст\" - добавить задачу");
        Console.WriteLine("view - показать все задачи");
        Console.WriteLine("exit - выход");
    }
}
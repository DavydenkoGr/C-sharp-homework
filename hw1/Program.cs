Console.WriteLine("Мини-калькулятор");
Console.WriteLine("Для выхода введите q или используйте ctrl+c");
Console.WriteLine();

while (true) {
    Console.Write("Введите первое число: ");
    string? input1 = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input1)) {
        Console.WriteLine("Ошибка: неверная команда");
        Console.WriteLine();
        continue;
    }

    if (input1 == "q") {
        Console.WriteLine("До свидания");
        break;
    }

    if (!double.TryParse(input1, out double num1)) {
        Console.WriteLine("Ошибка: неверная команда");
        Console.WriteLine();
        continue;
    }

    Console.Write("Введите второе число: ");
    string? input2 = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input2)) {
        Console.WriteLine("Ошибка: неверная команда");
        Console.WriteLine();
        continue;
    }

    if (input2 == "q") {
        Console.WriteLine("Пока");
        break;
    }

    if (!double.TryParse(input2, out double num2)) {
        Console.WriteLine("Ошибка: неверная команда");
        Console.WriteLine();
        continue;
    }

    Console.Write("Выберите операцию из доступных (+, -, *, /): ");
    string? operation = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(operation)) {
        Console.WriteLine("Ошибка: введите операцию");
        Console.WriteLine();
        continue;
    }

    if (operation == "q") {
        Console.WriteLine("Au revoir!");
        break;
    }

    double result = 0;

    if (operation == "+") {
        result = num1 + num2;
    } else if (operation == "-") {
        result = num1 - num2;
    } else if (operation == "*") {
        result = num1 * num2;
    } else if (operation == "/") {
        if (num2 == 0) {
            Console.WriteLine("Ошибка: на ноль делить нельзя!");
            Console.WriteLine();
            continue;
        }
        result = num1 / num2;
    } else {
        Console.WriteLine("Неизвестная операция!");
        Console.WriteLine();
        continue;
    }

    Console.WriteLine("Результат: " + num1 + " " + operation + " " + num2 + " = " + result);
    Console.WriteLine();
}

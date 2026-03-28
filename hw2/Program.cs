Console.WriteLine("Введите марку автомобиля или done для остановки ввода:");
Console.WriteLine("Доступные марки: Tesla, BMW, Lada, Kia, Audi");
Console.WriteLine();

while (true)
{
    Console.Write("Марка: ");
    string? input = Console.ReadLine();

    if (input == null || input.ToLower() == "done")
    {
        Console.WriteLine("До свидания!");
        break;
    }

    if (string.IsNullOrWhiteSpace(input))
    {
        continue;
    }

    CarType type;
    if (Enum.TryParse(input, true, out type))
    {
        ICar car = CarFactory.CreateCar(type);
        Console.WriteLine("Программа: «" + car.GetDescription() + "»");
    }
    else
    {
        Console.WriteLine("Неизвестная марка: " + input);
    }

    Console.WriteLine();
}

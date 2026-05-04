Console.WriteLine("Задача 1");
Console.WriteLine();

var products = new Repository<Product>();
products.Add(new Product(1, "Скакалка", 900));
products.Add(new Product(2, "Гантели 5кг", 4500));
products.Add(new Product(3, "Велосипед", 65000));
products.Add(new Product(4, "Кроссовки", 11000));

Console.WriteLine("Всего спорттоваров: " + products.Count);

Product? found = products.GetById(2);
if (found != null) {
    Console.WriteLine("Товар с Id=2: " + found.Name + " - " + found.Price);
} else {
    Console.WriteLine("Товар с Id=2 отсутствует =(");
}

Console.WriteLine("Поиск дороже 5000:");
foreach (var p in products.Find(p => p.Price > 5000)) {
    Console.WriteLine("  " + p.Name + " - " + p.Price);
}

try {
    products.Add(new Product(1, "Дубликат", 0));
} catch (InvalidOperationException ex) {
    Console.WriteLine("Поймали исключение: " + ex.Message + " =)");
}

Console.WriteLine();
Console.WriteLine("Тот же Repository<T> для User:");
var users = new Repository<User>();
users.Add(new User(42, "Гриша"));
users.Add(new User(52, "Миша"));
Console.WriteLine("Всего пользователей: " + users.Count);
Console.WriteLine("Пользователь с Id=52: " + users.GetById(52)?.Name);

Console.WriteLine();
Console.WriteLine("Задача 2");
Console.WriteLine();

var ints = new List<int> { 1, 2, 2, 3, 3, 3, 4, 1 };
Console.WriteLine("Distinct на int: " + string.Join(", ", CollectionUtils.Distinct(ints)));

var strs = new List<string> { "Tesla", "BMW", "Tesla", "Lada", "BMW" };
Console.WriteLine("Distinct на string: " + string.Join(", ", CollectionUtils.Distinct(strs)));

Console.WriteLine();
var brands = new List<string> { "Tesla", "BMW", "Lada", "Kia", "Audi" };
var byLength = CollectionUtils.GroupBy(brands, b => b.Length);
Console.WriteLine("GroupBy по длине названия:");
foreach (var pair in byLength) {
    Console.WriteLine("  " + pair.Key + ": " + string.Join(", ", pair.Value));
}

Console.WriteLine();
var counts1 = new Dictionary<string, int> { { "Tesla", 2 }, { "BMW", 1 }, { "Lada", 4 } };
var counts2 = new Dictionary<string, int> { { "Tesla", 3 }, { "Lada", 5 }, { "Audi", 1 } };
var merged = CollectionUtils.Merge(counts1, counts2, (a, b) => a + b);
Console.WriteLine("Merge с суммированием:");
foreach (var pair in merged) {
    Console.WriteLine("  " + pair.Key + ": " + pair.Value);
}

Console.WriteLine();
var allProducts = new List<Product>(products.GetAll());
var maxProduct = CollectionUtils.MaxBy(allProducts, p => p.Price);
Console.WriteLine("MaxBy по самому дорогому товару: " + maxProduct.Name + " - " + maxProduct.Price);

try {
    CollectionUtils.MaxBy(new List<Product>(), p => p.Price);
} catch (InvalidOperationException ex) {
    Console.WriteLine("Исключение на пустой коллекции: " + ex.Message);
}

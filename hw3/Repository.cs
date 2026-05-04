public interface IEntity {
    int Id { get; }
}

public class Repository<T> where T : IEntity {
    private Dictionary<int, T> items = new Dictionary<int, T>();

    public int Count => items.Count;

    public void Add(T item) {
        if (items.ContainsKey(item.Id)) {
            throw new InvalidOperationException("Элемент с таким айди: Id " + item.Id + " уже существует");
        }
        items[item.Id] = item;
    }

    public bool Remove(int id) {
        return items.Remove(id);
    }

    public T? GetById(int id) {
        if (items.TryGetValue(id, out T? item)) {
            return item;
        }
        
        return default;
    }

    public IReadOnlyList<T> GetAll() {
        return new List<T>(items.Values);
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate) {
        var result = new List<T>();
        foreach (var item in items.Values) {
            if (predicate(item)) {
                result.Add(item);
            }
        }

        return result;
    }
}

public class Product : IEntity {
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    public Product(int id, string name, decimal price) {
        Id = id;
        Name = name;
        Price = price;
    }
}

public class User : IEntity {
    public int Id { get; set; }
    public string Name { get; set; }

    public User(int id, string name) {
        Id = id;
        Name = name;
    }
}

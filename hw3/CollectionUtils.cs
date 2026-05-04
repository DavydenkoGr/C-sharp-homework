public static class CollectionUtils {
    public static List<T> Distinct<T>(List<T> source) {
        var seen = new HashSet<T>();
        var result = new List<T>();
        foreach (var item in source) {
            if (seen.Add(item)) {
                result.Add(item);
            }
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull {
        var result = new Dictionary<TKey, List<TValue>>();
        foreach (var item in source) {
            TKey key = keySelector(item);
            if (!result.ContainsKey(key)) {
                result[key] = new List<TValue>();
            }
            result[key].Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull {
        var result = new Dictionary<TKey, TValue>(first);
        foreach (var pair in second) {
            if (result.ContainsKey(pair.Key)) {
                result[pair.Key] = conflictResolver(result[pair.Key], pair.Value);
            } else {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey> {

        if (source.Count == 0) {
            throw new InvalidOperationException("Тут ничего нет =(");
        }

        T max = source[0];
        TKey maxKey = selector(max);
        for (int i = 1; i < source.Count; i++) {
            TKey currentKey = selector(source[i]);
            if (currentKey.CompareTo(maxKey) > 0) {
                max = source[i];
                maxKey = currentKey;
            }
        }

        return max;
    }
}

namespace Collections.Extensions {
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Object = UnityEngine.Object;

    public static class DictionaryExtensions {
        public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, Func<TValue> value) {
            if (!dict.ContainsKey(key)) {
                dict.Add(key, value());
            }

            return dict[key];
        }

        public static bool TryAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, Func<TValue> value) {
            if (!dict.ContainsKey(key)) {
                dict.Add(key, value());
                return true;
            }

            return false;
        }

        public static void RemoveInvalidKeys<TKey, TValue>(this Dictionary<TKey, TValue> dict) {
            var invalidKeys = dict.Keys.Where(k => k is Object unityObject && !unityObject).ToList();
            invalidKeys.ForEach(k => dict.Remove(k));
        }

        public static Dictionary<string, TValue> ToDictionary<TValue>(this IEnumerable<TValue> enumerable)
            where TValue : Object {
            return enumerable.ToDictionary(x => x.name, x => x);
        }
    }
}
using System;
using System.Collections.Generic;
namespace z2
{
    public class MyMultiMap<TKey, TValue>
    {
        private Dictionary<TKey, List<TValue>> data = new Dictionary<TKey, List<TValue>>();
        public void Add(TKey key, TValue value)
        {
            if (!data.ContainsKey(key))
            {
                data[key] = new List<TValue>();
            }
            data[key].Add(value);
        }
        public bool Remove(TKey key, TValue value)
        {
            if (!data.ContainsKey(key))
                return false;
            bool removed = data[key].Remove(value);
            if (data[key].Count == 0)
                data.Remove(key);
            return removed;
        }
        public List<TValue> Find(TKey key)
        {
            if (data.ContainsKey(key))
                return new List<TValue>(data[key]);
            return new List<TValue>();
        }
        public void PrintAll()
        {
            foreach (var pair in data)
            {
                Console.Write($"{pair.Key}: ");
                foreach (var v in pair.Value)
                    Console.Write($"{v} ");
                Console.WriteLine();
            }
        }
    }
}

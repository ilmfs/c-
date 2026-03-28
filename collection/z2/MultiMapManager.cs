using System;
using System.Collections.Generic;
namespace z2
{
    public class MultiMapManager<TKey, TValue>
    {
        private MyMultiMap<TKey, TValue> map = new MyMultiMap<TKey, TValue>();
        public void Add(TKey key, TValue value)
        {
            map.Add(key, value);
        }
        public void Remove(TKey key, TValue value)
        {
            map.Remove(key, value);
        }
        public List<TValue> Search(TKey key)
        {
            return map.Find(key);
        }
        public void Print()
        {
            map.PrintAll();
        }
    }
}

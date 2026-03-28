using System.Collections.Generic;

namespace z3
{
    public interface IListManager<T>
    {
        void Add(T item);
        void Remove(T item);
        T GetAt(int index);
        IEnumerable<T> GetAll();
    }
}

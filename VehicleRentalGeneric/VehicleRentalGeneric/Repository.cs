using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleRentalGeneric
{
    using System.Collections.Generic;

    public class Repository<TKey, T> : IRepository<TKey, T> where T : class
    {
        private Dictionary<TKey, T> storage = new Dictionary<TKey, T>();

        public void Add(TKey key, T item)
        {
            storage[key] = item;
        }

        public T GetById(TKey key)
        {
            return storage.ContainsKey(key) ? storage[key] : null;
        }

        public List<T> GetAll()
        {
            return new List<T>(storage.Values);
        }

        public void Update(TKey key, T item)
        {
            if (storage.ContainsKey(key))
                storage[key] = item;
        }

        public void Delete(TKey key)
        {
            if (storage.ContainsKey(key))
                storage.Remove(key);
        }
    }
}

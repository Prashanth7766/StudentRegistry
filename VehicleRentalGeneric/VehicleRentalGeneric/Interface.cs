using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleRentalGeneric
{
    using System.Collections.Generic;

    public interface IRepository<TKey, T> where T : class
    {
        void Add(TKey key, T item);
        T GetById(TKey key);
        List<T> GetAll();
        void Update(TKey key, T item);
        void Delete(TKey key);
    }
}

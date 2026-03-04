using System;
using System.Collections.Generic;
using System.Text;

namespace StudentRegistry
{
    public interface IRepository<TKey, TEntity> where TEntity : Person
    {
        void Add(TKey key, TEntity entity);
        TEntity GetById(TKey key);
        List<TEntity> GetAll();
        void Update(TKey key, TEntity entity);
        void Delete(TKey key);
    }

    public class Repository<TKey, TEntity> : IRepository<TKey, TEntity>
        where TEntity : Person
    {
        private Dictionary<TKey, TEntity> storage = new();

        public void Add(TKey key, TEntity entity)
        {
            storage.Add(key, entity);
        }

        public TEntity GetById(TKey key)
        {
            return storage.ContainsKey(key) ? storage[key] : null;
        }

        public List<TEntity> GetAll()
        {
            return storage.Values.ToList();
        }

        public void Update(TKey key, TEntity entity)
        {
            if (storage.ContainsKey(key))
                storage[key] = entity;
        }

        public void Delete(TKey key)
        {
            if (storage.ContainsKey(key))
                storage.Remove(key);
        }
    }

}

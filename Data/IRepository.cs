using System;
using System.Collections.Generic;
using CongratulationsApp.Domain;

namespace CongratulationsApp.Data
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> GetAll();
        T GetById(Guid id);
        void Add(T item);
        void Update(T item);
        void Delete(Guid id);
        void Save();
    }
}

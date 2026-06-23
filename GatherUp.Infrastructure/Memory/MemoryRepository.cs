using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Memory
{
    public class MemoryRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly List<T> memoryRepositoryList = new();
        public void Add(T entity)
        {
            memoryRepositoryList.Add(entity);
        }
        public T GetById(int id)
        {
            T item = memoryRepositoryList.FirstOrDefault(x => x.Id == id);
            if (item == null) throw new NotFoundException(typeof(T).Name, id);
            return item;
        }

        public IEnumerable<T> GetAll()
        {
            return memoryRepositoryList;
        }

        public void Update(T entity)
        {
            int index = memoryRepositoryList.FindIndex(x => x.Id == entity.Id);

            if (index != -1)
            {
                memoryRepositoryList[index] = entity;
            }

        }

        public void Delete(int id)
        {
            T entity = GetById(id);
            memoryRepositoryList.Remove(entity);
        }
    }
}

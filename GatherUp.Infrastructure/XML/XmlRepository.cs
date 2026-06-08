using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public class XmlRepository<T> : IRepository<T> where T : class, IEntity
    {
        private readonly string _filePath;
        public XmlRepository(string basePath)
        {
            _filePath = Path.Combine(basePath, $"{typeof(T).Name}s.xml");
        }

        public void Add(T entity){
            var list = XMLSerializer.Load<T>(_filePath);
            list.Add(entity);
            XMLSerializer.Save<T>(_filePath, list);
        }
        public T GetById(int id) {
            var list = XMLSerializer.Load<T>(_filePath);
            T item = list.FirstOrDefault(x => x.Id == id);
            return item;

        }

        public IEnumerable<T> GetAll()
        {
            var list = XMLSerializer.Load<T>(_filePath);
            return list;

        }
        public void Update(T entity){
            var list = XMLSerializer.Load<T>(_filePath);
            int index = list.FindIndex(x => x.Id == entity.Id);

            if (index != -1)
            {
                list[index] = entity;
            }
            XMLSerializer.Save<T>(_filePath, list);

        }
        public void Delete(int id)
        {
            var list = XMLSerializer.Load<T>(_filePath);
            T item = list.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                list.Remove(item);
                XMLSerializer.Save<T>(_filePath, list);

            }
        }
    }
}

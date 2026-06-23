using GatherUp.core.Exceptions;
using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.Infrastructure.XML
{
    public class XmlRepository<T> : IRepository<T> where T : class, IEntity, new()
    {
        protected readonly string xmlfilePath;
        public XmlRepository(string basePath)
        {
            xmlfilePath = Path.Combine(basePath, $"{typeof(T).Name}s.xml");
            if (!File.Exists(xmlfilePath))
                XMLSerializer.SaveToFile<List<T>>(xmlfilePath, new List<T>());
        }


        public virtual void Add(T entity)
        {
            var list = XMLSerializer.LoadFromFile<List<T>>(xmlfilePath);
            entity.Id = list.Any() ? list.Max(x => x.Id) + 1 : 1;
            list.Add(entity);
            XMLSerializer.SaveToFile<List<T>>(xmlfilePath, list);
        }
        public virtual T GetById(int id)
        {
            var list = XMLSerializer.LoadFromFile<List<T>>(xmlfilePath);
            T item = list.FirstOrDefault(x => x.Id == id);
            if (item == null) throw new NotFoundException(typeof(T).Name, id);
            return item;
        }

        //We added this function even though it was not in the requirements
        //in order to fill all interface requirements.
        public virtual IEnumerable<T> GetAll()
        {
            var list = XMLSerializer.LoadFromFile<List<T>>(xmlfilePath);
            return list;

        }
        public virtual void Update(T entity)
        {
            var list = XMLSerializer.LoadFromFile<List<T>>(xmlfilePath);
            int index = list.FindIndex(x => x.Id == entity.Id);

            
            if (index == -1) 
                throw new NotFoundException(typeof(T).Name, entity.Id);
          list[index] = entity;
            
            XMLSerializer.SaveToFile<List<T>>(xmlfilePath, list);


        }
        public virtual void Delete(int id)
        {
            var list = XMLSerializer.LoadFromFile<List<T>>(xmlfilePath);
            T item = list.FirstOrDefault(x => x.Id == id);
            if (item == null) throw new NotFoundException(typeof(T).Name, id);
            list.Remove(item);
            XMLSerializer.SaveToFile<List<T>>(xmlfilePath, list);
        }
    }
}
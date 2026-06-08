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
        protected readonly string xmlfilePath;
        public XmlRepository(string basePath)
        {
            xmlfilePath = Path.Combine(basePath, $"{typeof(T).Name}s.xml");
        }

        public virtual void Add(T entity){
            var list = XMLSerializer.Load<T>(xmlfilePath);
            list.Add(entity);
            XMLSerializer.Save<T>(xmlfilePath, list);
        }
        public virtual T GetById(int id) {
            var list = XMLSerializer.Load<T>(xmlfilePath);
            T item = list.FirstOrDefault(x => x.Id == id);
            return item;

        }

        //We added this function even though it was not in the requirements
        //in order to fill all interface requirements.
        public virtual IEnumerable<T> GetAll()
        {
            var list = XMLSerializer.Load<T>(xmlfilePath);
            return list;

        }
        public virtual void Update(T entity){
            var list = XMLSerializer.Load<T>(xmlfilePath);
            int index = list.FindIndex(x => x.Id == entity.Id);

            if (index != -1)
            {
                list[index] = entity;
            }
            XMLSerializer.Save<T>(xmlfilePath, list);

        }
        public virtual void Delete(int id)
        {
            var list = XMLSerializer.Load<T>(xmlfilePath);
            T item = list.FirstOrDefault(x => x.Id == id);

            if (item != null)
            {
                list.Remove(item);
                XMLSerializer.Save<T>(xmlfilePath, list);

            }
        }
    }
}

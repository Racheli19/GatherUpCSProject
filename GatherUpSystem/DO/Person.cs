using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization; 

namespace GatherUp.core.DO
{
    public class Person : IEntity
    {
        [XmlAttribute("id")]
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        public Person()
        {
            Name = string.Empty;
            Email = string.Empty;
            //We added these lines to the void constructor because of the serialization.

        }

    }
}

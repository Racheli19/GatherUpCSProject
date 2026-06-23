using GatherUp.core.Interfaces;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Serialization; 

namespace GatherUp.core.DO
{
    public abstract class Person : IEntity
    {
        [XmlAttribute("id")]
        public int Id { get; set; }

        public required string Name { get; set; }

        public required string Email { get; set; }

        [SetsRequiredMembers]
        public Person()
        {
            Name = string.Empty;
            Email = string.Empty;
            //Because of serialization, it was not efficient to use required, so we
            //also added validation checks to the BL layer.
        }

    }
}

using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.core.DO
{
    public record ReceiptDetails :IEntity
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string FilePath { get; set; }
        public ReceiptDetails()
        {
        }
    }
}

using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GatherUp.core.DO
{
    public class VendorAllocation :IEntity
    {
        [XmlAttribute("id")]
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal AmountOwed { get; set; }
        public bool HasReceipt { get; set; }
        public List<ReceiptDetails> Receipts { get; set; }
        [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
        public VendorAllocation()
        {
            Name = string.Empty;
            Receipts = new List<ReceiptDetails>();
        }
        public void AddReceipt(ReceiptDetails receipt)
        {
            Receipts.Add(receipt);
            HasReceipt = true;
        }
    }
}

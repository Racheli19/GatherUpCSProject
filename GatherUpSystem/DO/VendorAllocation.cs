using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.core.DO
{
    public class VendorAllocation :IEntity
    {
       public int Id { get; set; }
        public string Name { get; set; }
        public decimal AmountOwed { get; set; }
        public bool HasReceipt { get; set; }
        public List<ReceiptDetails> Receipts { get; private set; } = new();

        public void AddReceipt(ReceiptDetails receipt)
        {
            Receipts.Add(receipt);
            HasReceipt = true;
        }
    }
}

using GatherUp.core.DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.Infrastructure.Data
{
        public static class VendorData
        {
            public static List<VendorAllocation> Vendors { get; } = new()
        {
            new VendorAllocation
            {
                Id = 1,
                Name = "Event Catering Ltd",
                AmountOwed = 1500m
            },

            new VendorAllocation
            {
                Id = 2,
                Name = "Sound & Light Pro",
                AmountOwed = 800m
            },

            new VendorAllocation
            {
                Id = 3,
                Name = "Decoration Studio",
                AmountOwed = 600m
            }
        };

        static VendorData()
        {
            Vendors[0].AddReceipt(new ReceiptDetails { Id = 1, Amount = 500m, Date = new DateTime(2026, 6, 1) });
            Vendors[0].AddReceipt(new ReceiptDetails { Id = 2, Amount = 1000m, Date = new DateTime(2026, 6, 10) });
            Vendors[2].AddReceipt(new ReceiptDetails { Id = 3, Amount = 600m, Date = new DateTime(2026, 5, 25) });
        }
        }
    }
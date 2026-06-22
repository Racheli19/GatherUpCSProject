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
                Name = "Event Catering Ltd",
                AmountOwed = 1500m
            },

            new VendorAllocation
            {
                Name = "Sound & Light Pro",
                AmountOwed = 800m
            },

            new VendorAllocation
            {
                Name = "Decoration Studio",
                AmountOwed = 600m
            }
        };

        static VendorData()
        {
            Vendors[0].AddReceipt(new ReceiptDetails { Id = 1, ReceiptNumber = "RCP-001", Amount = 500m, Date = new DateTime(2026, 6, 1), FilePath = "" });
            Vendors[0].AddReceipt(new ReceiptDetails { Id = 2, ReceiptNumber = "RCP-002", Amount = 1000m, Date = new DateTime(2026, 6, 10), FilePath = "" });
            Vendors[2].AddReceipt(new ReceiptDetails { Id = 3, ReceiptNumber = "RCP-003", Amount = 600m, Date = new DateTime(2026, 5, 25), FilePath = "" });
        }
        }
    }
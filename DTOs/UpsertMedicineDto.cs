using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class UpsertMedicineDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal PurchaseRate { get; set; }
        public decimal SellingRate { get; set; }
        public int Stock { get; set; }
        public DateTime ManufacturingDate { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}

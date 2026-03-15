using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class CreateEventDto
    {
        public string EventName { get; set; } = string.Empty;
        public string MedicineOrCategory { get; set; } = string.Empty;
        public int DiscountPercentage { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}

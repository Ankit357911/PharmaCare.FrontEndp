using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.models
{
    public class EventResponse
    {
        public string? eventName { get; set; }
        public int? discountPercentage { get; set; }
        public string? medicineOrCategory { get; set; }
        public string? message { get; set; }
    }
}

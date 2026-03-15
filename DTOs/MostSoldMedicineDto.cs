using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class MostSoldMedicineDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public int TotalQuantity { get; set; }
    }

    
}

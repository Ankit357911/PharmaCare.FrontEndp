using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class RemoveMedicineStockDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public int RemoveFromStock { get; set; }
        public bool RemoveAll { get; set; }
    }
}

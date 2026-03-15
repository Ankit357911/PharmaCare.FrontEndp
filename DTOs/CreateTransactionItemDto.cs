using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class CreateTransactionItemDto
    {
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{

    public class TransactionResponseDto
    {
        public string TransactionCode { get; set; } = string.Empty;
        public decimal GrandTotal { get; set; }
    }
}

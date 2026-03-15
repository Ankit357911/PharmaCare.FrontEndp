using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class CreateTransactionDto
    {
        public string? CustomerName { get; set; }
        public string? MobileNumber { get; set; }
        public List<CreateTransactionItemDto> Items { get; set; } = new();
    }

}

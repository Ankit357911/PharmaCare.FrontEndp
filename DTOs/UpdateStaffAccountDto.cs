using System;
using System.Collections.Generic;
using System.Text;

namespace PharmaCare.DTOs
{
    public class UpdateStaffAccountDto
    {
        public string FullName { get; set; } = string.Empty;
        public string MobileNumber { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Account.DTOs
{
    public class RegisterDto
    {
        public required string DisplayName { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
        public string? City { get; set; }
    }
}

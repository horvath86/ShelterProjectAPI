using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.DTOs
{
    public class ApplicationDto
    {
        public required string Id { get; set; }
        public required string PetId { get; set; }
        public required string PetName { get; set; }
        public required string AdopterId { get; set; }
        public required string AdopterName { get; set; }
        public required string AdopterEmail { get; set; }
        public required string Message { get; set; }
        public required string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

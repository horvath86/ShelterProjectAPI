using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Applications.DTOs
{
    public class CreateApplicationDto
    {
        [Required]
        public required string PetId { get; set; }

        [Required]
        [MaxLength(1000)]
        public required string Message { get; set; }
    }
}

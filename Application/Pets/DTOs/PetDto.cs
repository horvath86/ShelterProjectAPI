using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.DTOs
{
    public class PetDto
    {
        public required string Id { get; set; } 
        public required string Name { get; set; }
        public required string Species { get; set; } 
        public required string Breed { get; set; }
        public int AgeInMonths { get; set; }
        public required string Gender { get; set; } 
        public required string City { get; set; }
        public required string Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAdopted { get; set; } 
    }
}

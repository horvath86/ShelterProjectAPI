using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Pet
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }
        public required string Species { get; set; } // "Dog" or "Cat"
        public required string Breed { get; set; }
        public int AgeInMonths { get; set; }
        public required string Gender { get; set; } // "Male" or "Female"
        public required string City { get; set; }
        public required string Description { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsAdopted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Shelter
        public required string ShelterId { get; set; }
        public AppUser Shelter { get; set; } = null!;
    }

}

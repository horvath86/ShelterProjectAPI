using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class AdoptionApplication
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Message { get; set; }
        public string Status { get; set; } = "Pending"; //"Pending", "Approved"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        //Pet
        public required string PetId { get; set; }
        public Pet Pet { get; set; } = null!;

        //adopter
        public required string AdopterId { get; set; }
        public AppUser Adopter { get; set; } = null!;
    }
}

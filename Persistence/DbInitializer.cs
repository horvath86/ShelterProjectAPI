using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence
{
    internal class DbInitializer
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (context.Pets.Any()) return;

            var pets = new List<Pet>
        {
            new()
            {
                Name = "Rex",
                Species = "Dog",
                Breed = "German Shepherd Mix",
                AgeInMonths = 24,
                Gender = "Male",
                City = "Apatin",
                Description = "Friendly, energetic dog who loves long walks by the Danube and gets along well with children."
            },
            new()
            {
                Name = "Luna",
                Species = "Cat",
                Breed = "European Shorthair",
                AgeInMonths = 10,
                Gender = "Female",
                City = "Sombor",
                Description = "Calm, affectionate indoor cat who enjoys sunny windowsills and quiet evenings."
            },
            new()
            {
                Name = "Bobi",
                Species = "Dog",
                Breed = "Golden Retriever Mix",
                AgeInMonths = 8,
                Gender = "Male",
                City = "Novi Sad",
                Description = "Playful puppy, vaccinated and microchipped, looking for an active family."
            },
            new()
            {
                Name = "Maza",
                Species = "Cat",
                Breed = "Tabby",
                AgeInMonths = 36,
                Gender = "Female",
                City = "Belgrade",
                Description = "Gentle rescue cat, sterilized and litter-trained, ideal for apartment living."
            }
        };

            context.Pets.AddRange(pets);
            await context.SaveChangesAsync();
        }
    }
}

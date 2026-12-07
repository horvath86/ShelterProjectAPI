using Domain;
using Microsoft.AspNetCore.Identity;

namespace Persistence;

public class DbInitializer
{
    public static async Task SeedData(
        AppDbContext context,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        if (!roleManager.Roles.Any())
        {
            await roleManager.CreateAsync(new IdentityRole("Shelter"));
            await roleManager.CreateAsync(new IdentityRole("Adopter"));
        }

        AppUser? shelterUser = await userManager.FindByEmailAsync("shelter@test.com");

        if (shelterUser == null)
        {
            shelterUser = new AppUser
            {
                DisplayName = "Danube Paws Shelter",
                UserName = "shelter@test.com",
                Email = "shelter@test.com",
                City = "Apatin"
            };
            await userManager.CreateAsync(shelterUser, "Pa$$w0rd");
            await userManager.AddToRoleAsync(shelterUser, "Shelter");

            var adopterUser = new AppUser
            {
                DisplayName = "Marko Adopter",
                UserName = "adopter@test.com",
                Email = "adopter@test.com",
                City = "Sombor"
            };
            await userManager.CreateAsync(adopterUser, "Pa$$w0rd");
            await userManager.AddToRoleAsync(adopterUser, "Adopter");
        }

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
                Description = "Friendly, energetic dog who loves long walks by the Danube and gets along well with children.",
                ShelterId = shelterUser.Id
            },
            new()
            {
                Name = "Luna",
                Species = "Cat",
                Breed = "European Shorthair",
                AgeInMonths = 10,
                Gender = "Female",
                City = "Sombor",
                Description = "Calm, affectionate indoor cat who enjoys sunny windowsills and quiet evenings.",
                ShelterId = shelterUser.Id
            },
            new()
            {
                Name = "Bobi",
                Species = "Dog",
                Breed = "Golden Retriever Mix",
                AgeInMonths = 8,
                Gender = "Male",
                City = "Novi Sad",
                Description = "Playful puppy, vaccinated and microchipped, looking for an active family.",
                ShelterId = shelterUser.Id
            },
            new()
            {
                Name = "Maza",
                Species = "Cat",
                Breed = "Tabby",
                AgeInMonths = 36,
                Gender = "Female",
                City = "Belgrade",
                Description = "Gentle rescue cat, sterilized and litter-trained, ideal for apartment living.",
                ShelterId = shelterUser.Id
            }
        };

        context.Pets.AddRange(pets);
        await context.SaveChangesAsync();
    }
}

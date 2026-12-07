using Application.Pets.DTOs;
using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Commands
{
    public class EditPet
    {
        public class Command : IRequest<bool>
        {
            public required string Id { get; set; }      
            public required EditPetDto PetDto { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var pet = await context.Pets.FindAsync([request.Id], cancellationToken);

                if (pet == null)
                {
                    return false;
                }

                var dto = request.PetDto;

                pet.Name = dto.Name.Trim();
                pet.Species = dto.Species.Trim();
                pet.Breed = dto.Breed.Trim();
                pet.AgeInMonths = dto.AgeInMonths;
                pet.Gender = dto.Gender.Trim();
                pet.City = dto.City.Trim();
                pet.Description = dto.Description.Trim();
                pet.ImageUrl = dto.ImageUrl;
                pet.IsAdopted = dto.IsAdopted;

                await context.SaveChangesAsync(cancellationToken);
                return true;

               
            }
        }
    }
}

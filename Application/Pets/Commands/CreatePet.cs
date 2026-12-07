using Application.Pets.DTOs;
using Domain;
using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Commands
{
    public class CreatePet
    {
        public class Command : IRequest<PetDto>
        {
            public required CreatePetDto PetDto { get; set; }
            public required string ShelterId { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, PetDto>
        {
            public async Task<PetDto> Handle(Command request, CancellationToken cancellationToken)
            {
                var dto = request.PetDto;

                var pet = new Pet
                {
                    Name = dto.Name,
                    Species = dto.Species,
                    Breed = dto.Breed,
                    AgeInMonths = dto.AgeInMonths,
                    Gender = dto.Gender,
                    City = dto.City,
                    Description = dto.Description,
                    ImageUrl = dto.ImageUrl,
                    ShelterId = request.ShelterId
                };

                context.Pets.Add(pet);
                await context.SaveChangesAsync(cancellationToken);

                return new PetDto
                {
                    Id = pet.Id,
                    Name = pet.Name,
                    Species = pet.Species,
                    Breed = pet.Breed,
                    AgeInMonths = pet.AgeInMonths,
                    Gender = pet.Gender,
                    City = pet.City,
                    Description = pet.Description,
                    ImageUrl = pet.ImageUrl
                };
            }
        }
    }
}

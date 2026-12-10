using Application.Applications.DTOs;
using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Applications.Queries
{
    public class GetPetApplications
    {
        public class Query : IRequest<Result<List<ApplicationDto>>>
        {
            public required string PetId { get; set; }
            public required string ShelterId { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Query, Result<List<ApplicationDto>>>
        {
            public async Task<Result<List<ApplicationDto>>> Handle(Query request, CancellationToken cancellationToken)
            {
                var pet = await context.Pets
                .FirstOrDefaultAsync(p => p.Id == request.PetId, cancellationToken);

                if (pet == null)
                    return Result<List<ApplicationDto>>.Failure("Pet not found", 404);

                if (pet.ShelterId != request.ShelterId)
                    return Result<List<ApplicationDto>>.Failure("You do not own this pet", 403);

                var applications = await context.AdoptionApplications
                    .Where(a => a.PetId == request.PetId)
                    .OrderByDescending(a => a.CreatedAt)
                    .Select(a => new ApplicationDto
                    {
                        Id = a.Id,
                        PetId = a.PetId,
                        PetName = a.Pet.Name,
                        AdopterId = a.AdopterId,
                        AdopterName = a.Adopter.DisplayName ?? a.Adopter.UserName!,
                        AdopterEmail = a.Adopter.Email!,
                        Message = a.Message ?? string.Empty,
                        Status = a.Status,
                        CreatedAt = a.CreatedAt
                    })
                    .ToListAsync(cancellationToken);

                return Result<List<ApplicationDto>>.Success(applications);
            }
        }
    }
}

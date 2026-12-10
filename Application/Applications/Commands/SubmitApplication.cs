using Application.Applications.DTOs;
using Application.Core;
using Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.Applications.Commands
{
    public class SubmitApplication
    {
        public class Command : IRequest<Result<string>>
        {
            public required CreateApplicationDto ApplicationDto { get; set; }
            public required string AdopterId { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var pet = await context.Pets.FindAsync([request.ApplicationDto.PetId], cancellationToken);
                if (pet == null)
                {
                    return Result<string>.Failure("Pet not found", 404);
                }
                if (pet.IsAdopted)
                {
                    return Result<string>.Failure("This pet is already adopted", 400);
                }

                var alreadyApplied = await context.AdoptionApplications.AnyAsync(
                a => a.PetId == pet.Id && a.AdopterId == request.AdopterId && a.Status == "Pending",
                cancellationToken);

                if (alreadyApplied)
                {
                    return Result<string>.Failure("You already have a pending application for this pet", 400);
                }
                var application = new AdoptionApplication
                {
                    PetId = pet.Id,
                    AdopterId = request.AdopterId,
                    Message = request.ApplicationDto.Message
                };

                context.AdoptionApplications.Add(application);
                var success = await context.SaveChangesAsync(cancellationToken) > 0;

                return success
                    ? Result<string>.Success(application.Id)
                    : Result<string>.Failure("Failed to submit application", 400);
            }
        }
    }
}

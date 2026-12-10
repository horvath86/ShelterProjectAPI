using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;


namespace Application.Applications.Commands
{
    public class ReviewApplication
    {
        public class Command : IRequest<Result<Unit>>
        {
            public required string ApplicationId { get; set; }
            public required string ShelterId { get; set; }
            public required bool Approved { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, Result<Unit>>
        {
            public async Task<Result<Unit>> Handle(Command request, CancellationToken cancellationToken)
            {
                var application = await context.AdoptionApplications
                    .Include(a => a.Pet)
                    .FirstOrDefaultAsync(a => a.Id == request.ApplicationId, cancellationToken);

                if (application == null) 
                {
                    return Result<Unit>.Failure("Application not found", 404);
                }

                if (application.Pet.ShelterId != request.ShelterId)
                {
                    return Result<Unit>.Failure("You dont own this pet", 403);
                }

                if (application.Status != "Pending")
                {
                    return Result<Unit>.Failure("Application has already been reviewed", 400);
                }

                if (request.Approved)
                {
                    if (application.Pet.IsAdopted)
                    {
                        return Result<Unit>.Failure("Pet is already adopted", 400);
                    }

                    application.Status = "Approved";
                    application.Pet.IsAdopted = true;

                    var otherPending = await context.AdoptionApplications
                    .Where(a => a.PetId == application.PetId && a.Id != application.Id && a.Status == "Pending")
                    .ToListAsync(cancellationToken);

                    foreach (var other in otherPending)
                    {
                        other.Status = "Rejected";
                    }
                }
                else
                {
                    application.Status = "Rejected";
                }

                //if at least one row affected
                var success = await context.SaveChangesAsync(cancellationToken) > 0;

                return success
                    ? Result<Unit>.Success(Unit.Value)
                    : Result<Unit>.Failure("Failed to update application status", 400);
            }
        }
    }
}

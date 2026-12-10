using Domain;
using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Commands
{
    public class DeletePet
    {
        public class Command : IRequest<PetActionResult>
        {
            public required string Id { get; set; }
            public required string UserId { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, PetActionResult>
        {
            public async Task<PetActionResult> Handle(Command request, CancellationToken cancellationToken)
            {
                var existingPet = await context.Pets.FindAsync([request.Id], cancellationToken);

                if (existingPet == null)
                {
                    return PetActionResult.NotFound;
                }
                if (existingPet.ShelterId != request.UserId) 
                { 
                    return PetActionResult.Forbidden; 
                }

                context.Pets.Remove(existingPet);
                await context.SaveChangesAsync(cancellationToken);
                return PetActionResult.Success;
            }
        }
    }
}

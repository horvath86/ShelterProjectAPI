using MediatR;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Commands
{
    public class DeletePet
    {
        public class Command : IRequest<bool>
        {
            public required string Id { get; set; }
        }

        public class Handler(AppDbContext context) : IRequestHandler<Command, bool>
        {
            public async Task<bool> Handle(Command request, CancellationToken cancellationToken)
            {
                var existingPet = await context.Pets.FindAsync([request.Id], cancellationToken);

                if (existingPet == null)
                {
                    return false;
                }

                context.Pets.Remove(existingPet);
                await context.SaveChangesAsync(cancellationToken);
                return true;
            }
        }
    }
}

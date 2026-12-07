using Application.Pets.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;



namespace Application.Pets.Queries
{
    public class GetPetDetails
    {
        public class Query : IRequest<PetDto?> 
        {
            public required string Id { get; set; } 
        }

        public class Handler(AppDbContext context) : IRequestHandler<Query, PetDto?>
        {
            public async Task<PetDto?> Handle(Query request, CancellationToken cancellationToken)
            {
                return await context.Pets
                    .Where(p => p.Id == request.Id)
                    .Select(p => new PetDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Species = p.Species,
                        Breed = p.Breed,
                        AgeInMonths = p.AgeInMonths,
                        Gender = p.Gender,
                        City = p.City,
                        Description = p.Description,
                        ImageUrl = p.ImageUrl,
                        IsAdopted = p.IsAdopted
                    })
                    .FirstOrDefaultAsync(cancellationToken);
            }
        }
    }
    

    
    
}

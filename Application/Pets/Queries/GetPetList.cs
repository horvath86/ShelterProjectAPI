using Application.Pets.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;


namespace Application.Pets.Queries
{
    public class GetPetList
    {
        public class Query : IRequest<List<PetDto>> 
        {
            public string? Species { get; set; }
            public string? City { get; set; }
            public bool? OnlyAvailable { get; set; }
        }
        
        public class Handler(AppDbContext context) : IRequestHandler<Query, List<PetDto>>
        {
            public async Task<List<PetDto>> Handle(Query request, CancellationToken cancellationToken)
            {
                var query = context.Pets.AsQueryable();

                if (!String.IsNullOrWhiteSpace(request.Species))
                {
                    query = query.Where(p => p.Species == request.Species);
                }

                if (!String.IsNullOrWhiteSpace(request.City))
                {
                    query = query.Where(p => p.City == request.City);
                }

                if (request.OnlyAvailable == true)
                {
                    query = query.Where(p => p.IsAdopted == false);
                }

                return await query
                    .OrderByDescending(p => p.CreatedAt)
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
                    .ToListAsync(cancellationToken);
            }
        }
        
    }
}

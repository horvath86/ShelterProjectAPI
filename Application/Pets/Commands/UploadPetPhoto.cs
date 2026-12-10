using Application.Core;
using Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Pets.Commands
{
    public class UploadPetPhoto
    {
        public class Command : IRequest<Result<string>>
        {
            public required string PetId { get; set; }
            public required string ShelterId { get; set; }

            public IFormFile? File { get; set; }            
        }

        public class Handler(AppDbContext context, IPhotoService photoService) : IRequestHandler<Command, Result<string>>
        {
            public async Task<Result<string>> Handle(Command request, CancellationToken cancellationToken)
            {
                var pet = await context.Pets.FindAsync([request.PetId], cancellationToken);

                if (pet == null)
                {
                    return Result<string>.Failure("Pet could not be found", 404);
                }

                if (pet.ShelterId != request.ShelterId)
                {
                    return Result<string>.Failure("You do not own this pet", 403);
                }

                if (request.File == null)
                {
                    return Result<string>.Failure("No file uploaded", 400);
                }

                var uploadResult = await photoService.AddPhoto(request.File);

                if (uploadResult == null)
                {
                    return Result<string>.Failure("Could not add picture", 400);
                }

                if (pet.ImagePublicId != null)
                {
                    await photoService.DeletePhoto(pet.ImagePublicId);
                }

                pet.ImageUrl = uploadResult.Url;
                pet.ImagePublicId = uploadResult.PublicId;

                var uploaded = await context.SaveChangesAsync(cancellationToken) > 0;

                if (uploaded)
                {
                    return Result<string>.Success(uploadResult.Url);
                }
                else
                {
                    return Result<string>.Failure("could not save picture", 400);
                }
            }
        }
    }
}

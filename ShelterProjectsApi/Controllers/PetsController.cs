using Application.Pets.Commands;
using Application.Pets.DTOs;
using Application.Pets.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ShelterProjectsApi.Controllers
{
    
    public class PetsController() : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<PetDto>>> getPets([FromQuery] GetPetList.Query query)
        {
            return await Mediator.Send(query);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PetDto>> getPet(string id)
        {
            var pet = await Mediator.Send(new GetPetDetails.Query {Id=id});

            if (pet == null)
            {
                return NotFound();
            }

            return pet;
        }

        [Authorize(Roles = "Shelter")]
        [HttpPost]
        public async Task<ActionResult<PetDto>> postPet(CreatePetDto petDto) 
        {
            var userId = GetUserId();
            if (userId == null) 
            { 
                return Unauthorized(); 
            }
            var createdPet = await Mediator.Send(new CreatePet.Command { PetDto = petDto, ShelterId = userId});

            return CreatedAtAction(nameof(getPet), new { id = createdPet.Id }, createdPet);
        }

        [Authorize(Roles = "Shelter")]
        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> editPet(string id, EditPetDto petDto)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await Mediator.Send(new EditPet.Command { Id = id, PetDto = petDto, UserId=userId });

            return result switch
            {
                PetActionResult.NotFound => NotFound(),
                PetActionResult.Forbidden => Forbid(),
                _ => NoContent()
            };
        }

        [Authorize(Roles = "Shelter")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> deletePet(string id)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Unauthorized();
            }

            var result = await Mediator.Send(new DeletePet.Command { Id = id, UserId=userId });

            return result switch
            {
                PetActionResult.NotFound => NotFound(),
                PetActionResult.Forbidden => Forbid(),
                _ => NoContent()
            };
        }

        [Authorize(Roles = "Shelter")]
        [HttpPost("{id}/photo")]
        public async Task<ActionResult<string>> UploadPetPhoto(string id, IFormFile file)
        {
            var userId = GetUserId();
            if (userId == null) return Unauthorized();

            var result = await Mediator.Send(new UploadPetPhoto.Command
            {
                PetId = id,
                ShelterId = userId,
                File = file
            });

            return HandleResult(result);
        }
    }
}

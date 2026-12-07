using Application.Pets.Commands;
using Application.Pets.DTOs;
using Application.Pets.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ShelterProjectsApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PetsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<PetDto>>> getPets([FromQuery] GetPetList.Query query)
        {
            return await mediator.Send(query);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PetDto>> getPet(string id)
        {
            var pet = await mediator.Send(new GetPetDetails.Query {Id=id});

            if (pet == null)
            {
                return NotFound();
            }

            return pet;
        }

        [HttpPost]
        public async Task<ActionResult<PetDto>> postPet(CreatePetDto petDto) 
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            var createdPet = await mediator.Send(new CreatePet.Command { PetDto = petDto, ShelterId = userId});

            return CreatedAtAction(nameof(getPet), new { id = createdPet.Id }, createdPet);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<bool>> editPet(string id, EditPetDto petDto)
        {
            var existingPet = await mediator.Send(new EditPet.Command { Id = id, PetDto = petDto });

            if (!existingPet)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> deletePet(string id)
        {
            var existingPet = await mediator.Send(new DeletePet.Command { Id = id });

            if (!existingPet)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

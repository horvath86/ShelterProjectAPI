using Application.Applications.Commands;
using Application.Applications.DTOs;
using Application.Applications.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ShelterProjectsApi.Controllers;

public class ApplicationsController : BaseApiController
{
    public record SubmitRequest(string PetId, string? Message);
    public record ReviewRequest(bool Approved);

    
    [Authorize(Roles = "Adopter")]
    [HttpGet("my")]
    public async Task<ActionResult<List<ApplicationDto>>> GetMyApplications()
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return HandleResult(await Mediator.Send(new GetMyApplications.Query { AdopterId = userId }));
    }

 
    [Authorize(Roles = "Adopter")]
    [HttpPost]
    public async Task<ActionResult<string>> SubmitApplication([FromBody] CreateApplicationDto dto)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return HandleResult(await Mediator.Send(new SubmitApplication.Command
        {
            ApplicationDto = dto,
            AdopterId = userId
        }));
    }


    [Authorize(Roles = "Shelter")]
    [HttpGet("pet/{petId}")]
    public async Task<ActionResult<List<ApplicationDto>>> GetPetApplications(string petId)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return HandleResult(await Mediator.Send(new GetPetApplications.Query
        {
            PetId = petId,
            ShelterId = userId
        }));
    }

  
    [Authorize(Roles = "Shelter")]
    [HttpPut("{id}/review")]
    public async Task<ActionResult<Unit>> ReviewApplication(string id, [FromBody] ReviewRequest request)
    {
        var userId = GetUserId();
        if (userId == null) return Unauthorized();

        return HandleResult(await Mediator.Send(new ReviewApplication.Command
        {
            ApplicationId = id,
            ShelterId = userId,
            Approved = request.Approved
        }));
    }
}

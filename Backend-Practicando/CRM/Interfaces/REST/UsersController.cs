using System.Net.Mime;
using Backend_Practicando.CRM.Domain.Services;
using Backend_Practicando.CRM.Interfaces.REST.Resources;
using Backend_Practicando.CRM.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Backend_Practicando.CRM.Interfaces.REST;


[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Users")]
public class UsersController(
    IUserCommandService userCommandService)
: ControllerBase
{
  
    [HttpPost]
    [SwaggerOperation(
        Summary = "Create User",
        Description = "Creates a new user (subscriber) in the StreamVerse platform. Validates business rules including name length, uniqueness, and status-dependent requirements.",
        OperationId = "CreateUser")]
    [SwaggerResponse(201, "User created successfully.", typeof(UserResource))]
    [SwaggerResponse(400, "Invalid input data or business rule violation.")]
    [SwaggerResponse(409, "User with the same first name and last name already exists.")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserResource resource)
    {
        try
        {
            var createUserCommand =
                CreateUserCommandFromResourceAssembler.ToCommandFromResource(resource);
            var result = await userCommandService.Handle(createUserCommand);
            
            if (result is null)
                return StatusCode(500, new { message = "An error occurred while creating the user." });
            
            var userResource = UserResourceFromEntityAssembler.ToResourceFromEntity(result);
            return StatusCode(201, userResource);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("already exists"))
                return Conflict(new { message = ex.Message });
            
            return StatusCode(500, new { message = "An error occurred while processing the request." });
        }
    }
}


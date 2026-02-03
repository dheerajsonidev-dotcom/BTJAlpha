using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Registrations.Commands.Create;
using BTJAlpha.Application.Features.Registrations.Commands.Delete;
using BTJAlpha.Application.Features.Registrations.Commands.Update;
using BTJAlpha.Application.Features.Registrations.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]
public class RegistrationController : BaseApiController<RegistrationController>
{
    // ============================
    // GET ALL REGISTRATIONS
    // ============================
    [AllowAnonymous]
    [HttpPost("get-all")]
    public async Task<IActionResult> GetAll(
        [FromBody] GetAllRegistrationsQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    // ============================
    // CREATE REGISTRATION
    // ============================
    [HttpPost("create")]
    // [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(
        CreateRegistrationCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    // ============================
    // UPDATE REGISTRATION
    // ============================
    [HttpPut("update/{id}")]
    // [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateRegistrationCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        return Ok(await _mediator.Send(command));
    }

    // ============================
    // DELETE REGISTRATION
    // ============================
    [HttpDelete("delete/{id}")]
    // [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Ok(await _mediator.Send(
            new DeleteRegistrationCommand { Id = id }));
    }
}

using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Clients.Command.UpdateStatus;
using BTJAlpha.Application.Features.Clients.Queries.GetAll;
using BTJAlpha.Application.Requests.Clients;
using BTJAlpha.Appplication.Features.Clients.Command.Create;
using BTJAlpha.Appplication.Features.Clients.Command.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]

public class ClientController : BaseApiController<ClientController>
{

    [HttpPost("get-all")]
    //[Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
    public async Task<IActionResult> GetAll([FromBody] GetAllClientQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    [HttpPost("create")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(CreateClientCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("update/{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(Guid id, UpdateClientCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    [HttpPatch("status/{id}")]
    public async Task<IActionResult> UpdateStatus(
    Guid id,
    [FromBody] UpdateClientStatusRequest request)
    {
        var command = new UpdateClientStatusCommand
        {
            Id = id,
            IsActive = request.IsActive
        };

        return Ok(await _mediator.Send(command));
    }

}

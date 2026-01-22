using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Leads.Commands.Create;
using BTJAlpha.Application.Features.Leads.Commands.Delete;
using BTJAlpha.Application.Features.Leads.Commands.Update;
using BTJAlpha.Application.Features.Leads.Commands.UpdateStatus;
using BTJAlpha.Application.Features.Leads.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]
public class LeadController : BaseApiController<LeadController>
{

    [AllowAnonymous]
    [HttpPost("get-all")]
    public async Task<IActionResult> GetAll(
        [FromBody] GetAllLeadsQuery request)
    {
        return Ok(await _mediator.Send(request));
    }


    [HttpPost("create")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(
        CreateLeadCommand command)
    {
        return Ok(await _mediator.Send(command));
    }


    [HttpPut("update/{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateLeadCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        return Ok(await _mediator.Send(command));
    }


    [HttpPatch("update-status/{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        UpdateLeadStatusCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        return Ok(await _mediator.Send(command));
    }


    [HttpDelete("delete/{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Ok(await _mediator.Send(
            new DeleteLeadCommand { Id = id }));
    }
}

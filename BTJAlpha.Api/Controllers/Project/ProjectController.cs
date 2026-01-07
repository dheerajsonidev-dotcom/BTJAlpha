using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Project.Command.Create;
using BTJAlpha.Application.Features.Project.Command.Delete;
using BTJAlpha.Application.Features.Project.Command.Update;
using BTJAlpha.Application.Features.Project.Queries.GetAll;
using BTJAlpha.Application.Features.Project.Command.Create;
using BTJAlpha.Application.Features.Project.Command.Delete;
using BTJAlpha.Application.Features.Project.Command.Update;
using BTJAlpha.Application.Features.Project.Queries.GetAll;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zenvy.Api.Controllers;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]

public class ProjectController : BaseApiController<ProjectController>
{

    [HttpPost("get-all")]
    [Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
    public async Task<IActionResult> GetAll([FromBody] GetAllProjectQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    [HttpPost("create")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(CreateProjectCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("update/{id}")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(int id, UpdateProjectCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await _mediator.Send(new DeleteProjectCommand { Id = id }));
    }

}

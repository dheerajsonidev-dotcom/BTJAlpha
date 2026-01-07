using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Invoice.Command.Create;
using BTJAlpha.Application.Features.Invoice.Command.Delete;
using BTJAlpha.Application.Features.Invoice.Command.Update;
using BTJAlpha.Application.Features.Invoice.Queries.GetAll;
using BTJAlpha.Application.Features.Invoice.Command.Create;
using BTJAlpha.Application.Features.Invoice.Command.Delete;
using BTJAlpha.Application.Features.Invoice.Command.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]

public class InvoiceController : BaseApiController<InvoiceController>
{

    [HttpPost("get-all")]
    [Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
    public async Task<IActionResult> GetAll([FromBody] GetAllInvoiceQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    [HttpPost("create")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(CreateInvoiceCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("update/{id}")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(int id, UpdateInvoiceCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Delete(int id)
    {
        return Ok(await _mediator.Send(new DeleteInvoiceCommand { Id = id }));
    }

}

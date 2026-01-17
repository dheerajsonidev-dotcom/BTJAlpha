using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Invoices.Command.Create;
using BTJAlpha.Application.Features.Invoices.Command.Delete;
using BTJAlpha.Application.Features.Invoices.Command.Download;
using BTJAlpha.Application.Features.Invoices.Command.Update;
using BTJAlpha.Application.Features.Invoices.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

[Route("api/[controller]")]
[ApiController]

public class InvoiceController : BaseApiController<InvoiceController>
{
    [AllowAnonymous]
    [HttpPost("get-all")]
    //[Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
    public async Task<IActionResult> GetAll([FromBody] GetAllInvoiceQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

    [HttpPost("create")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Create(CreateInvoiceCommand command)
    {
            return Ok(await _mediator.Send(command));
    }

    [HttpPut("update/{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    public async Task<IActionResult> Update(Guid id, UpdateInvoiceCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    //[HttpDelete("{id}")]
    //[Authorize(Roles = RoleConstant.Administrator)]
    //public async Task<IActionResult> Delete(int id)
    //{
    //    return Ok(await _mediator.Send(new DeleteInvoiceCommand { Id = id }));
    //}

    [HttpPost("download")]
    public async Task<IActionResult> Download([FromBody] DownloadInvoiceCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.Succeeded)
            return BadRequest(result.Messages);

        return File(
            result.Data,
            "application/pdf",
            $"Invoice_{DateTime.Now:yyyyMMdd}.pdf"
        );
    }

}

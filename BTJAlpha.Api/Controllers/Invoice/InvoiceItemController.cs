//using BTJAlpha.Api.Controllers;
//using BTJAlpha.Application.Features.Invoices.InvoiceItems.Command.Create;
//using BTJAlpha.Application.Features.Invoices.InvoiceItems.Command.Delete;
//using BTJAlpha.Application.Features.Invoices.InvoiceItems.Command.Update;
//using BTJAlpha.Application.Features.Invoices.InvoiceItems.Queries.GetAll;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

//[Route("api/[controller]")]
//[ApiController]

//public class InvoiceItemController : BaseApiController<InvoiceItemController>
//{

//    [HttpPost("get-all")]
//    //[Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
//    public async Task<IActionResult> GetAll([FromBody] GetAllInvoiceItemQuery request)
//    {
//        return Ok(await _mediator.Send(request));
//    }

//    [HttpPost("create")]
//    //[Authorize(Roles = RoleConstant.Administrator)]
//    public async Task<IActionResult> Create(CreateInvoiceItemCommand command)
//    {
//        return Ok(await _mediator.Send(command));
//    }

//    [HttpPut("update/{id}")]
//    //[Authorize(Roles = RoleConstant.Administrator)]
//    public async Task<IActionResult> Update(int id, UpdateInvoiceItemCommand command)
//    {
//        if (id != command.Id) return BadRequest();
//        return Ok(await _mediator.Send(command));
//    //}

//    //[HttpDelete("{id}")]
//    //[Authorize(Roles = RoleConstant.Administrator)]
//    //public async Task<IActionResult> Delete(int id)
//    //{
//    //    return Ok(await _mediator.Send(new DeleteInvoiceItemCommand { Id = id }));
//    //}

//}

//using BTJAlpha.Api.Controllers;
//using BTJAlpha.Application.Features.Clients.Addresses.Command.Create;
//using BTJAlpha.Application.Features.Clients.Addresses.Command.Delete;
//using BTJAlpha.Application.Features.Clients.Addresses.Command.Update;
//using BTJAlpha.Application.Features.Clients.Addresses.Queries.GetAll;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using static BTJAlpha.Shared.Constants.Common.ApplicationConstants;

//[Route("api/[controller]")]
//[ApiController]

//public class AddressController : BaseApiController<AddressController>
//{

//    [HttpPost("get-all")]
//    [Authorize(Roles = RoleConstant.Administrator)] // Both can see themes (User needs it for dropdowns maybe)
//    public async Task<IActionResult> GetAll([FromBody] GetAllAddressQuery request)
//    {
//        return Ok(await _mediator.Send(request));
//    }

//    [HttpPost("create")]
//    [Authorize(Roles = RoleConstant.Administrator)]
//    public async Task<IActionResult> Create(CreateAddressCommand command)
//    {
//        return Ok(await _mediator.Send(command));
//    }

//    [HttpPut("update/{id}")]
//    [Authorize(Roles = RoleConstant.Administrator)]
//    public async Task<IActionResult> Update(Guid id, UpdateAddressCommand command)
//    {
//        if (id != command.Id) return BadRequest();
//        return Ok(await _mediator.Send(command));
//    }

//    //[HttpDelete("{id}")]
//    //[Authorize(Roles = RoleConstant.Administrator)]
//    //public async Task<IActionResult> Delete(int id)
//    //{
//    //    return Ok(await _mediator.Send(new DeleteAddressCommand { Id = id }));
//    //}

//}

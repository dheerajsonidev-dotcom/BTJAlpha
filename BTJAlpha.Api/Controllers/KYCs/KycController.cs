using BTJAlpha.Api.Controllers;
using BTJAlpha.Application.Features.Kyc.Queries.GetAll;
using BTJAlpha.Application.Features.Kyc.Queries.GetByClient;
using BTJAlpha.Application.Features.KYCs.Command;
using BTJAlpha.Application.Features.KYCs.Command.Delete;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class KycController : BaseApiController<KycController>
{
    [HttpPost("get-all")]
    public async Task<IActionResult> GetAll([FromBody] GetAllKycQuery request)
    {
        return Ok(await _mediator.Send(request));
    }

 

    [HttpPost("create")]
    public async Task<IActionResult> Create(CreateKycCommand command)
    {
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("update/{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateKycCommand command)
    {
        if (id != command.Id) return BadRequest();
        return Ok(await _mediator.Send(command));
    }

    [HttpGet("client/{clientId}")]
    public async Task<IActionResult> GetByClient(Guid clientId)
    {
        return Ok(await _mediator.Send(new GetKycByClientQuery
        {
            ClientId = clientId
        }));
    }

    // ✅ DELETE KYC
    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        return Ok(await _mediator.Send(new DeleteKycCommand
        {
            Id = id
        }));
    }
}

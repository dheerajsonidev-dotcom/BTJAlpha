using BTJAlpha.Application.Features.Leads.Commands.Create;
using BTJAlpha.Application.Features.Leads.Commands.Delete;
using BTJAlpha.Application.Features.Leads.Commands.Update;
using BTJAlpha.Application.Features.Leads.Queries.GetAll;
using BTJAlpha.Application.Features.Leads.Commands.UpdateStatus;
using BTJAlpha.Application.Responses.Leads;
using BTJAlpha.Shared.Wrapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BTJAlpha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LeadController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost("Get-All")]
        public async Task<IActionResult> GetAll(
        [FromBody] GetAllLeadsQuery query)
        {
            var result = await _mediator.Send(query);
            return Ok(result);
        }



        [HttpPost("Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateLeadCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateLeadCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(
                    Result<Guid>.Fail("Lead ID mismatch"));
            }

            var result = await _mediator.Send(command);
            return Ok(result);
        }


        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(
                new DeleteLeadCommand { Id = id });

            return Ok(result);
        }


        [HttpPatch("Update-Status/{id}")]
        public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateLeadStatusCommand command)
        {
            if (id != command.Id)
            {
                return BadRequest(
                    Result<Guid>.Fail("Lead ID mismatch"));
            }

            var result = await _mediator.Send(command);
            return Ok(result);
        }


    }
}

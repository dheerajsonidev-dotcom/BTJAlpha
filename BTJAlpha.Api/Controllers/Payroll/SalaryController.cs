using BTJAlpha.Application.Features.Payroll.Commands.Create;
using BTJAlpha.Application.Features.Payroll.Commands.GenerateSlip;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BTJAlpha.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryController : BaseApiController<SalaryController>
    {
        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateSalaryCommand command)
        {
            return Ok(await _mediator.Send(command));
        }

        [HttpPost("generate-slip")]
        public async Task<IActionResult> GenerateSlip(
            GenerateSalarySlipCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
    }
}

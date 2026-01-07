using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BTJAlpha.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class BaseApiController<T> : ControllerBase
    {
        private IMediator _mediatorInstance;
        private ILogger<T> _loggerInstance;
        //private ICsvExportService _csvExportServiceInstance;

        protected IMediator _mediator => _mediatorInstance ??=
    HttpContext.RequestServices.GetRequiredService<IMediator>();

        protected ILogger<T> _logger => _loggerInstance ??= HttpContext.RequestServices.GetService<ILogger<T>>();
        //protected ICsvExportService _csvExportService => _csvExportServiceInstance ??= HttpContext.RequestServices.GetService<ICsvExportService>();
    }
}

using BTJAlpha.Application.Interfaces.Common;

namespace BTJAlpha.Infrastructure.Services.Common
{
    public class DateTimeService : IDateTimeService
    {
        public DateTime NowUtc => DateTime.UtcNow;
    }
}

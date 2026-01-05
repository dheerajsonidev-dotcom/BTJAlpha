using Zenvy.Application.Interfaces.Common;

namespace Zenvy.Infrastructure.Services.Common
{
    public class DateTimeService : IDateTimeService
    {
        public DateTime NowUtc => DateTime.UtcNow;
    }
}

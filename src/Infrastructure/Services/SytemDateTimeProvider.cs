using GazpromBackendTest.Application.Common.Interfaces;

namespace GazpromBackendTest.Infrastructure.Services;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

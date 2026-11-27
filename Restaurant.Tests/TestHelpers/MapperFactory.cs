using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Restaurant.Application.Services.Mapping;

namespace Restaurant.Tests.TestHelpers;

internal static class MapperFactory
{
    public static IMapper Create()
        => new MapperConfiguration(
                config => config.AddProfile<ApplicationProfile>(),
                NullLoggerFactory.Instance)
            .CreateMapper();
}

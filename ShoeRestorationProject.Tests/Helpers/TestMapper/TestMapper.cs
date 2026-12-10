using Mapster;
using MapsterMapper;

namespace ShoeRestorationProject.Tests.Helpers.TestMapper;

public static class TestMapper
{
    public static IMapper CreateMapper()
    {
        var config = new TypeAdapterConfig();
        config.Scan(typeof(Program).Assembly);

        return new Mapper(config);
    }
}
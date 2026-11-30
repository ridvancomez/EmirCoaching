using EmirCoaching.Business.Common;
using EmirCoaching.Business.Mapping;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Tests.Helpers;

// Gerçek DtoMapper; dosya yolları PublicBaseUrl ile tam URL'ye çevrilir
public static class TestMapper
{
    public const string PublicBaseUrl = "https://api.test";

    public static DtoMapper Create() => new(Options.Create(new StorageOptions { PublicBaseUrl = PublicBaseUrl }));
}

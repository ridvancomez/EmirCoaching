using System.Reflection;
using AwesomeAssertions;
using EmirCoaching.Business.Mapping;
using EmirCoaching.Tests.Helpers;

namespace EmirCoaching.Tests.Common;

// Kural bekçisi: eşlemeler elle yazıldığı için yeni eklenen bir alanın DtoMapper'da unutulması burada yakalanır.
// Kaynak nesnenin düz alanları dolu değerlerle kurulur; hedefte aynı adlı (ve aynı tipli) alan aynı değeri almalıdır.
// Yanıttaki *Url alanı kaynaktaki *Path'in tam URL'sidir.
public class DtoMapperTests
{
    // İstekte olup entity'ye doğrudan yazılmayan alanlar: alt kayıtlar servislerde kurulur, onaylar ConsentRecord'a gider
    private static readonly HashSet<string> RequestFieldsNotOnEntity =
        ["Id", "Tags", "Modules", "Highlights", "Metrics", "Items", "PrivacyAccepted", "HealthDataConsent"];

    private readonly DtoMapper _mapper = TestMapper.Create();

    [Fact]
    public void ResponseMappings_CopyEveryMatchingEntityField()
    {
        var failures = new List<string>();

        foreach (var method in PublicMethods().Where(m => m.ReturnType.Name.EndsWith("Response") && m.GetParameters().Length == 1))
        {
            var source = Filled(method.GetParameters()[0].ParameterType);
            var response = method.Invoke(_mapper, [source])!;

            foreach (var target in response.GetType().GetProperties())
            {
                var expected = ExpectedResponseValue(source, target.Name, out var matched);
                if (matched && !Equals(target.GetValue(response), expected))
                    failures.Add($"{method.Name}: {source.GetType().Name} → {response.GetType().Name}.{target.Name}");
            }
        }

        failures.Should().BeEmpty();
    }

    [Fact]
    public void RequestMappings_CopyEveryRequestFieldToEntity()
    {
        var failures = new List<string>();

        foreach (var method in PublicMethods().Where(m => m.Name is "Apply" or "ToEntity"))
        {
            var requestType = method.GetParameters()[0].ParameterType;
            var request = Filled(requestType);
            var entity = method.Name == "Apply"
                ? method.Invoke(_mapper, [request, Activator.CreateInstance(method.GetParameters()[1].ParameterType)])!
                : method.Invoke(_mapper, [request])!;

            foreach (var field in requestType.GetProperties())
            {
                var entityField = entity.GetType().GetProperty(field.Name);
                if (entityField is null)
                {
                    if (!RequestFieldsNotOnEntity.Contains(field.Name))
                        failures.Add($"{method.Name}: {requestType.Name}.{field.Name} entity'de yok");
                    continue;
                }

                // Aynı adlı ama farklı tipli alan dönüştürülür (ör. iletişim formunda "evde" → PackageLocation)
                if (Underlying(entityField.PropertyType) == Underlying(field.PropertyType)
                    && !Equals(entityField.GetValue(entity), field.GetValue(request)))
                    failures.Add($"{method.Name}: {requestType.Name}.{field.Name} → {entity.GetType().Name}.{field.Name}");
            }
        }

        failures.Should().BeEmpty();
    }

    private static IEnumerable<MethodInfo> PublicMethods() =>
        typeof(DtoMapper).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

    // Kaynakta aynı adlı düz alan → aynı değer; *Url → kaynaktaki *Path'in tam URL'si
    private static object? ExpectedResponseValue(object source, string name, out bool matched)
    {
        var same = source.GetType().GetProperty(name);
        if (same is not null && IsSimple(same.PropertyType))
        {
            matched = true;
            return same.GetValue(source);
        }

        var path = name.EndsWith("Url") ? source.GetType().GetProperty(name[..^3] + "Path") : null;
        matched = path is not null;
        return path?.GetValue(source) is string value ? TestMapper.PublicBaseUrl + value : null;
    }

    // Düz alanları ayırt edilebilir değerlerle doldurur (koleksiyon ve navigation boş kalır)
    private static object Filled(Type type)
    {
        var instance = Activator.CreateInstance(type)!;
        var seed = 7;
        foreach (var property in type.GetProperties().Where(p => p.CanWrite && IsSimple(p.PropertyType)))
            property.SetValue(instance, SampleValue(property, seed++));
        return instance;
    }

    private static object SampleValue(PropertyInfo property, int seed)
    {
        var type = Underlying(property.PropertyType);
        if (type == typeof(string))
            return property.Name.EndsWith("Path") ? $"/uploads/test/{property.Name}.jpg" : $"{property.Name}-{seed}";
        if (type == typeof(bool))
            return true;
        if (type.IsEnum)
        {
            var values = Enum.GetValues(type); // varsayılan (ilk) değerden farklısı, eşlenmediği anlaşılsın
            return values.GetValue(values.Length > 1 ? 1 : 0)!;
        }
        if (type == typeof(DateTime))
            return new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(seed);
        if (type == typeof(DateTimeOffset))
            return new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddDays(seed);
        return Convert.ChangeType(seed, type);
    }

    private static bool IsSimple(Type type)
    {
        var t = Underlying(type);
        return t.IsPrimitive || t.IsEnum || t == typeof(string) || t == typeof(decimal)
            || t == typeof(DateTime) || t == typeof(DateTimeOffset);
    }

    private static Type Underlying(Type type) => Nullable.GetUnderlyingType(type) ?? type;
}

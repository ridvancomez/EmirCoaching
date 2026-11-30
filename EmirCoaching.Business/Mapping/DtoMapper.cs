using EmirCoaching.Business.Common;
using EmirCoaching.DataAccess.Repositories.Abstract;
using Microsoft.Extensions.Options;

namespace EmirCoaching.Business.Mapping;

// Entity ↔ DTO eşlemeleri elle yazılır (AutoMapper kaldırıldı: ücretsiz sürümde güvenlik açığı, yenisi lisanslı).
// Dosyalar alana göre bölünür (DtoMapper.Packages.cs, ...). Kurallar:
// - ToResponse / To{X}Response: entity → yanıt. Dosya yolları (*Path) yanıtta *Url alanına tam URL olarak çıkar.
// - ToEntity: Create isteği → yeni entity; Apply: istek → var olan entity (güncelleme). Yalnızca düz alanlar;
//   Id ve alt koleksiyonlar (modül, ölçüm, etiket) servislerde kurulur.
// Yeni bir alan eklenince buraya da eklenir; DtoMapperTests eksik kalan alanı yakalar.
public sealed partial class DtoMapper(IOptions<StorageOptions> options)
{
    private readonly StorageOptions _storage = options.Value;

    // Repository'nin sayfalı entity listesini sayfalı yanıta çevirir
    public static PagedResult<TResponse> ToPaged<TEntity, TResponse>(PagedList<TEntity> page, Func<TEntity, TResponse> map) =>
        new(page.Items.Select(map).ToList(), page.TotalCount, page.Page, page.Size);

    // DB'deki göreli yol → tam URL (kural: StorageOptions.ToPublicUrl); isteğe bağlı görsel null kalır
    private string? Url(string? path) => path is null ? null : _storage.ToPublicUrl(path);

    private string RequiredUrl(string path) => _storage.ToPublicUrl(path);
}

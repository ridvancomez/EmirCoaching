namespace EmirCoaching.Business.Services.Abstract;

// Brevo'daki bülten kişi listesi. Bülten ve abonelikten çıkma Brevo'da yönetilir; hoş geldin maili de
// Brevo otomasyonuyla gider. Başarısızlıkta exception fırlatır; yeniden deneme BrevoWorker'dadır.
public interface INewsletterListClient
{
    // Kişiyi listeye ekler; daha önce çıkmışsa (sitede yeniden onay verdiği için) aboneliği yeniden açılır
    Task AddAsync(string email, CancellationToken cancellationToken);

    // Kişiyi Brevo'dan tamamen siler (KVKK silme talebi); zaten yoksa sorun değil
    Task RemoveAsync(string email, CancellationToken cancellationToken);
}

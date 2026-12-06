using EmirCoaching.Entities.Entities;

namespace EmirCoaching.Business.Services.Abstract;

// Koça giden bildirimler. Mail üçüncü taraf sağlayıcıdan (yurt dışı) geçtiği için kişisel ve sağlık verisi
// içermez: yalnızca kayıt numarası, paket ve panel linki.
public interface IAdminNotificationService
{
    void DietFormSubmitted(DietFormSubmission submission, Package package);
    void ContactMessageReceived(ContactMessage message, Package? package);
}

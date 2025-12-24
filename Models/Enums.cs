namespace UcakRezervasyon.Models
{
    /// <summary>
    /// Koltuk tiplerini belirten enum
    /// </summary>
    public enum KoltukTipi
    {
        Ekonomi,
        Business
    }

    /// <summary>
    /// Rezervasyon durumlarını belirten enum
    /// </summary>
    public enum RezervasyonDurum
    {
        Aktif,
        Iptal,
        Tamamlandi
    }
}
using System;

namespace UcakRezervasyon.Models
{
    public class Rezervasyon
    {
        private string rezervasyonNo;
        private Yolcu yolcu;
        private Ucus ucus;
        private Koltuk koltuk;
        private DateTime rezervasyonTarihi;
        private double toplamFiyat;
        private RezervasyonDurum durum;

        public string RezervasyonNo
        {
            get { return rezervasyonNo; }
            private set { rezervasyonNo = value; }
        }

        public Yolcu Yolcu
        {
            get { return yolcu; }
            private set { yolcu = value; }
        }

        public Ucus Ucus
        {
            get { return ucus; }
            private set { ucus = value; }
        }

        public Koltuk Koltuk
        {
            get { return koltuk; }
            private set { koltuk = value; }
        }

        public DateTime RezervasyonTarihi
        {
            get { return rezervasyonTarihi; }
            private set { rezervasyonTarihi = value; }
        }

        public double ToplamFiyat
        {
            get { return toplamFiyat; }
            private set { toplamFiyat = value; }
        }

        public RezervasyonDurum Durum
        {
            get { return durum; }
            private set { durum = value; }
        }

        public Rezervasyon(Yolcu yolcu, Ucus ucus, Koltuk koltuk, double toplamFiyat)
        {
            this.rezervasyonNo = RezervasyonNoOlustur();
            this.yolcu = yolcu;
            this.ucus = ucus;
            this.koltuk = koltuk;
            this.rezervasyonTarihi = DateTime.Now;
            this.toplamFiyat = toplamFiyat;
            this.durum = RezervasyonDurum.Aktif;
        }

        private string RezervasyonNoOlustur()
        {
            string tarih = DateTime.Now.ToString("yyyyMMdd");
            string saat = DateTime.Now.ToString("HHmmss");
            string rastgele = Guid.NewGuid().ToString().Substring(0, 4).ToUpper();
            
            return $"RZV-{tarih}-{saat}-{rastgele}";
        }

        public void IptalEt()
        {
            if (durum == RezervasyonDurum.Iptal)
            {
                throw new InvalidOperationException("Rezervasyon zaten iptal edilmiş.");
            }

            if (durum == RezervasyonDurum.Tamamlandi)
            {
                throw new InvalidOperationException("Tamamlanmış rezervasyon iptal edilemez.");
            }

            koltuk.IptalEt();
            durum = RezervasyonDurum.Iptal;

            Console.WriteLine($"Rezervasyon {RezervasyonNo} iptal edildi.");
        }

        public void TamamlandiOlarakIsaretle()
        {
            if (durum != RezervasyonDurum.Aktif)
            {
                throw new InvalidOperationException("Sadece aktif rezervasyonlar tamamlanabilir.");
            }

            durum = RezervasyonDurum.Tamamlandi;
        }

        public string BilgileriGoster()
        {
            return $"╔════════════════════════════════════════════╗\n" +
                   $"║        REZERVASYON BİLGİLERİ              ║\n" +
                   $"╠════════════════════════════════════════════╣\n" +
                   $"║ Rezervasyon No: {RezervasyonNo,-22} ║\n" +
                   $"║ Tarih: {RezervasyonTarihi,-32:dd/MM/yyyy HH:mm} ║\n" +
                   $"║ Durum: {Durum,-33} ║\n" +
                   $"╠════════════════════════════════════════════╣\n" +
                   $"║ Yolcu: {Yolcu.AdSoyad,-33} ║\n" +
                   $"║ TC No: {Yolcu.TCNo,-33} ║\n" +
                   $"╠════════════════════════════════════════════╣\n" +
                   $"║ Uçuş No: {Ucus.UcusNo,-31} ║\n" +
                   $"║ Rota: {Ucus.KalkisYeri} → {Ucus.VarisYeri,-25} ║\n" +
                   $"║ Tarih: {Ucus.KalkisTarihi,-32:dd/MM/yyyy} ║\n" +
                   $"║ Saat: {Ucus.KalkisSaati,-33} ║\n" +
                   $"║ Koltuk: {Koltuk.KoltukNo} ({Koltuk.Tip}){"",20} ║\n" +
                   $"╠════════════════════════════════════════════╣\n" +
                   $"║ Toplam Fiyat: {ToplamFiyat,-26:C2} ║\n" +
                   $"╚════════════════════════════════════════════╝";
        }

        public override string ToString()
        {
            return $"{RezervasyonNo} - {Yolcu.AdSoyad} - {Ucus.UcusNo} ({Durum})";
        }
    }
}
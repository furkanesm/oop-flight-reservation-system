using System;
using System.Collections.Generic;
using System.Linq;

namespace UcakRezervasyon.Models
{
    public class Musteri : Kullanici
    {
        private string tcNo;
        private string telefon;

        public string TCNo
        {
            get { return tcNo; }
            private set { tcNo = value; }
        }

        public string Telefon
        {
            get { return telefon; }
            set { telefon = value; }
        }

        public Musteri(string kullaniciAdi, string sifre, string adSoyad, string email, string tcNo, string telefon)
            : base(kullaniciAdi, sifre, adSoyad, email)
        {
            this.tcNo = tcNo;
            this.telefon = telefon;
        }

        public override string BilgileriGoster()
        {
            return $"Müşteri: {AdSoyad} - TC: {TCNo} - Tel: {Telefon} - Email: {Email}";
        }

        public List<Ucus> UcusAra(string kalkisYeri, string varisYeri, DateTime tarih, List<Ucus> ucusListesi)
        {
            var sonuclar = ucusListesi.Where(u =>
                u.KalkisYeri.ToLower() == kalkisYeri.ToLower() &&
                u.VarisYeri.ToLower() == varisYeri.ToLower() &&
                u.KalkisTarihi.Date == tarih.Date
            ).ToList();

            return sonuclar;
        }

        public Rezervasyon RezervasyonOlustur(Ucus ucus, Koltuk koltuk, List<Rezervasyon> rezervasyonListesi)
        {
            if (ucus == null)
                throw new ArgumentNullException(nameof(ucus));
            
            if (koltuk == null)
                throw new ArgumentNullException(nameof(koltuk));

            if (!koltuk.MusaitMi)
                throw new InvalidOperationException("Seçilen koltuk müsait değil.");

            var yolcu = new Yolcu(this.TCNo, this.AdSoyad, DateTime.Now.AddYears(-30), this.Telefon, this.Email);

            int kalanGun = (ucus.KalkisTarihi - DateTime.Now).Days;
            double fiyat = ucus.FiyatHesapla(koltuk.Tip, kalanGun);

            var rezervasyon = new Rezervasyon(yolcu, ucus, koltuk, fiyat);

            koltuk.Rezerve();

            rezervasyonListesi.Add(rezervasyon);

            Console.WriteLine($"Rezervasyon başarıyla oluşturuldu: {rezervasyon.RezervasyonNo}");
            return rezervasyon;
        }

        public bool RezervasyonIptalEt(string rezervasyonNo, List<Rezervasyon> rezervasyonListesi)
        {
            var rezervasyon = rezervasyonListesi.FirstOrDefault(r => r.RezervasyonNo == rezervasyonNo);

            if (rezervasyon != null && rezervasyon.Durum == RezervasyonDurum.Aktif)
            {
                rezervasyon.IptalEt();
                Console.WriteLine($"Rezervasyon {rezervasyonNo} iptal edildi.");
                return true;
            }

            Console.WriteLine($"Rezervasyon {rezervasyonNo} bulunamadı veya zaten iptal edilmiş.");
            return false;
        }

        public List<Rezervasyon> RezervasyonlariGoruntule(List<Rezervasyon> rezervasyonListesi)
        {
            return rezervasyonListesi.Where(r => r.Yolcu.TCNo == this.TCNo).ToList();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace UcakRezervasyon.Models
{
    public class Ucus
    {
        private string ucusNo;
        private string kalkisYeri;
        private string varisYeri;
        private DateTime kalkisTarihi;
        private TimeSpan kalkisSaati;
        private Ucak ucak;
        private double temelFiyat;
        private List<Koltuk> koltuklar;

        public string UcusNo
        {
            get { return ucusNo; }
            private set { ucusNo = value; }
        }

        public string KalkisYeri
        {
            get { return kalkisYeri; }
            set { kalkisYeri = value; }
        }

        public string VarisYeri
        {
            get { return varisYeri; }
            set { varisYeri = value; }
        }

        public DateTime KalkisTarihi
        {
            get { return kalkisTarihi; }
            set { kalkisTarihi = value; }
        }

        public TimeSpan KalkisSaati
        {
            get { return kalkisSaati; }
            set { kalkisSaati = value; }
        }

        public Ucak Ucak
        {
            get { return ucak; }
            private set { ucak = value; }
        }

        public double TemelFiyat
        {
            get { return temelFiyat; }
            set { temelFiyat = value; }
        }

        public List<Koltuk> Koltuklar
        {
            get { return koltuklar; }
            private set { koltuklar = value; }
        }

        public int BosKoltukSayisi
        {
            get { return koltuklar.Count(k => k.MusaitMi); }
        }

        public Ucus(string ucusNo, string kalkisYeri, string varisYeri, DateTime kalkisTarihi, TimeSpan kalkisSaati, Ucak ucak, double temelFiyat)
        {
            this.ucusNo = ucusNo;
            this.kalkisYeri = kalkisYeri;
            this.varisYeri = varisYeri;
            this.kalkisTarihi = kalkisTarihi;
            this.kalkisSaati = kalkisSaati;
            this.ucak = ucak;
            this.temelFiyat = temelFiyat;
            this.koltuklar = ucak.KoltuklariOlustur();
        }

        public List<Koltuk> MusaitKoltuklariGetir()
        {
            return koltuklar.Where(k => k.MusaitMi).ToList();
        }

        public void KoltukDurumunuGuncelle(string koltukNo, bool musaitMi)
        {
            var koltuk = koltuklar.FirstOrDefault(k => k.KoltukNo == koltukNo);
            
            if (koltuk != null)
            {
                if (musaitMi)
                    koltuk.IptalEt();
                else
                    koltuk.Rezerve();
            }
        }

        public double DolulukOraniHesapla()
        {
            int toplamKoltuk = koltuklar.Count;
            int doluKoltuk = toplamKoltuk - BosKoltukSayisi;
            return toplamKoltuk > 0 ? (double)doluKoltuk / toplamKoltuk : 0;
        }

        public double FiyatHesapla(KoltukTipi koltukTipi, int kalanGun)
        {
            double fiyat = temelFiyat;

            // 1. Koltuk Tipi Çarpanı
            if (koltukTipi == KoltukTipi.Business)
            {
                fiyat *= 2.5;
            }

            // 2. Doluluk Oranı Çarpanı
            double doluluk = DolulukOraniHesapla();
            if (doluluk >= 0.8)
                fiyat *= 1.5;
            else if (doluluk >= 0.6)
                fiyat *= 1.3;
            else if (doluluk >= 0.4)
                fiyat *= 1.1;

            // 3. Kalan Gün Çarpanı
            if (kalanGun <= 3)
                fiyat *= 1.8;
            else if (kalanGun <= 7)
                fiyat *= 1.4;
            else if (kalanGun <= 14)
                fiyat *= 1.2;
            else if (kalanGun >= 60)
                fiyat *= 0.8;

            // 4. Sezon Çarpanı
            int ay = kalkisTarihi.Month;
            if ((ay >= 6 && ay <= 8) || (ay == 12 || ay == 1))
            {
                fiyat *= 1.3;
            }

            return Math.Round(fiyat, 2);
        }

        public string BilgileriGoster()
        {
            return $"Uçuş No: {UcusNo}\n" +
                   $"Rota: {KalkisYeri} → {VarisYeri}\n" +
                   $"Tarih: {KalkisTarihi.ToShortDateString()} - Saat: {KalkisSaati}\n" +
                   $"Uçak: {Ucak.Model}\n" +
                   $"Müsait Koltuk: {BosKoltukSayisi}/{Koltuklar.Count}\n" +
                   $"Doluluk: %{(DolulukOraniHesapla() * 100):F1}\n" +
                   $"Temel Fiyat: {TemelFiyat:C2}";
        }

        public override string ToString()
        {
            return $"{UcusNo} - {KalkisYeri} → {VarisYeri} ({KalkisTarihi.ToShortDateString()})";
        }
    }
}
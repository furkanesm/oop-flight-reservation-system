using System;
using System.Collections.Generic;
using System.Linq;

namespace UcakRezervasyon.Models
{
    public class Admin : Kullanici
    {
        private string adminID;

        public string AdminID
        {
            get { return adminID; }
            private set { adminID = value; }
        }

        public Admin(string kullaniciAdi, string sifre, string adSoyad, string email, string adminID)
            : base(kullaniciAdi, sifre, adSoyad, email)
        {
            this.adminID = adminID;
        }

        public override string BilgileriGoster()
        {
            return $"Admin: {AdSoyad} - ID: {AdminID} - Email: {Email}";
        }

        public void UcusEkle(Ucus ucus, List<Ucus> ucusListesi)
        {
            if (ucus == null)
            {
                throw new ArgumentNullException(nameof(ucus), "Uçuş nesnesi null olamaz.");
            }

            ucusListesi.Add(ucus);
            Console.WriteLine($"Uçuş {ucus.UcusNo} başarıyla eklendi.");
        }

        public bool UcusGuncelle(string ucusNo, List<Ucus> ucusListesi, Ucus yeniUcus)
        {
            var ucus = ucusListesi.FirstOrDefault(u => u.UcusNo == ucusNo);
            
            if (ucus != null)
            {
                ucusListesi.Remove(ucus);
                ucusListesi.Add(yeniUcus);
                Console.WriteLine($"Uçuş {ucusNo} güncellendi.");
                return true;
            }
            
            Console.WriteLine($"Uçuş {ucusNo} bulunamadı.");
            return false;
        }

        public bool UcusSil(string ucusNo, List<Ucus> ucusListesi)
        {
            var ucus = ucusListesi.FirstOrDefault(u => u.UcusNo == ucusNo);
            
            if (ucus != null)
            {
                ucusListesi.Remove(ucus);
                Console.WriteLine($"Uçuş {ucusNo} silindi.");
                return true;
            }
            
            Console.WriteLine($"Uçuş {ucusNo} bulunamadı.");
            return false;
        }

        public List<Ucus> TumUcuslariListele(List<Ucus> ucusListesi)
        {
            return ucusListesi;
        }

        public List<Rezervasyon> TumRezervasyonlariGor(List<Rezervasyon> rezervasyonListesi)
        {
            return rezervasyonListesi;
        }
    }
}
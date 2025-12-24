using System;

namespace UcakRezervasyon.Models
{
    public class Yolcu
    {
        private string tcNo;
        private string adSoyad;
        private DateTime dogumTarihi;
        private string telefon;
        private string email;

        public string TCNo
        {
            get { return tcNo; }
            private set { tcNo = value; }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set { adSoyad = value; }
        }

        public DateTime DogumTarihi
        {
            get { return dogumTarihi; }
            set { dogumTarihi = value; }
        }

        public string Telefon
        {
            get { return telefon; }
            set { telefon = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public int Yas
        {
            get
            {
                var bugun = DateTime.Today;
                var yas = bugun.Year - dogumTarihi.Year;
                if (dogumTarihi.Date > bugun.AddYears(-yas))
                    yas--;
                return yas;
            }
        }

        public Yolcu(string tcNo, string adSoyad, DateTime dogumTarihi, string telefon, string email)
        {
            if (string.IsNullOrWhiteSpace(tcNo) || tcNo.Length != 11)
            {
                throw new ArgumentException("TC Kimlik No 11 haneli olmalıdır.", nameof(tcNo));
            }

            this.tcNo = tcNo;
            this.adSoyad = adSoyad;
            this.dogumTarihi = dogumTarihi;
            this.telefon = telefon;
            this.email = email;
        }

        public string BilgileriGoster()
        {
            return $"Yolcu: {AdSoyad}\n" +
                   $"TC No: {TCNo}\n" +
                   $"Yaş: {Yas}\n" +
                   $"Telefon: {Telefon}\n" +
                   $"Email: {Email}";
        }

        public override string ToString()
        {
            return $"{AdSoyad} ({TCNo})";
        }
    }
}
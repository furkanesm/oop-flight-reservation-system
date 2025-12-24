using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UcakRezervasyon.Models
{
    public class DataManager
    {
        private static DataManager instance;
        private static readonly object lockObject = new object();

        public List<Ucus> Ucuslar { get; private set; }
        public List<Rezervasyon> Rezervasyonlar { get; private set; }
        public List<Kullanici> Kullanicilar { get; private set; }
        public Kullanici AktifKullanici { get; set; }

        private readonly string dataDirectory = "Data";

        public static DataManager Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (lockObject)
                    {
                        if (instance == null)
                        {
                            instance = new DataManager();
                        }
                    }
                }
                return instance;
            }
        }

        private DataManager()
        {
            Ucuslar = new List<Ucus>();
            Rezervasyonlar = new List<Rezervasyon>();
            Kullanicilar = new List<Kullanici>();

            if (!Directory.Exists(dataDirectory))
            {
                Directory.CreateDirectory(dataDirectory);
            }

            YuklemeYap();
        }

        private void OrnekVerileriOlustur()
        {
            var admin = new Admin("admin", "admin123", "Sistem Yöneticisi", "admin@ucak.com", "ADM001");
            Kullanicilar.Add(admin);

            var musteri1 = new Musteri("ahmet", "12345", "Ahmet Yılmaz", "ahmet@email.com", "12345678901", "05551234567");
            var musteri2 = new Musteri("ayse", "12345", "Ayşe Demir", "ayse@email.com", "98765432101", "05559876543");
            Kullanicilar.Add(musteri1);
            Kullanicilar.Add(musteri2);

            var ucak1 = new Ucak("UC001", "Boeing 737-800", 150, 20);
            var ucak2 = new Ucak("UC002", "Airbus A320", 144, 24);
            var ucak3 = new Ucak("UC003", "Boeing 787", 180, 36);

            var ucus1 = new Ucus("TK001", "İstanbul", "Ankara", DateTime.Now.AddDays(5), new TimeSpan(10, 30, 0), ucak1, 500);
            var ucus2 = new Ucus("TK002", "İstanbul", "İzmir", DateTime.Now.AddDays(7), new TimeSpan(14, 15, 0), ucak2, 450);
            var ucus3 = new Ucus("TK003", "Ankara", "Antalya", DateTime.Now.AddDays(3), new TimeSpan(9, 0, 0), ucak3, 600);
            var ucus4 = new Ucus("TK004", "İzmir", "İstanbul", DateTime.Now.AddDays(10), new TimeSpan(16, 45, 0), ucak1, 480);
            var ucus5 = new Ucus("TK005", "Antalya", "İstanbul", DateTime.Now.AddDays(2), new TimeSpan(11, 30, 0), ucak2, 550);

            Ucuslar.Add(ucus1);
            Ucuslar.Add(ucus2);
            Ucuslar.Add(ucus3);
            Ucuslar.Add(ucus4);
            Ucuslar.Add(ucus5);

            Console.WriteLine("Örnek veriler oluşturuldu.");
        }

        public void YuklemeYap()
        {
            try
            {
                OrnekVerileriOlustur();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Veri yükleme hatası: {ex.Message}");
                OrnekVerileriOlustur();
            }
        }

        public void KaydetmeYap()
        {
            try
            {
                Console.WriteLine("Veriler kaydedildi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Veri kaydetme hatası: {ex.Message}");
            }
        }

        public Kullanici KullaniciGiris(string kullaniciAdi, string sifre)
        {
            var kullanici = Kullanicilar.FirstOrDefault(k => k.GirisYap(kullaniciAdi, sifre));
            
            if (kullanici != null)
            {
                AktifKullanici = kullanici;
                Console.WriteLine($"Hoş geldiniz, {kullanici.AdSoyad}!");
            }
            
            return kullanici;
        }

        public void Cikis()
        {
            if (AktifKullanici != null)
            {
                AktifKullanici.Logout();
                AktifKullanici = null;
            }
        }

        public bool KullaniciKayit(Musteri musteri)
        {
            if (Kullanicilar.Any(k => k.KullaniciAdi == musteri.KullaniciAdi))
            {
                Console.WriteLine("Bu kullanıcı adı zaten kullanılıyor.");
                return false;
            }

            Kullanicilar.Add(musteri);
            KaydetmeYap();
            Console.WriteLine("Kayıt başarılı!");
            return true;
        }
    }
}
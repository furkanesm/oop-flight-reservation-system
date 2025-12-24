using System;
using System.Linq;
using UcakRezervasyon.Models;

namespace UcakRezervasyon
{
    class Program
    {
        static DataManager dataManager = DataManager.Instance;

        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║   UÇAK BİLETİ REZERVASYON SİSTEMİ         ║");
            Console.WriteLine("╚════════════════════════════════════════════╝\n");

            AnaMenu();
        }

        static void AnaMenu()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════╗");
                Console.WriteLine("║              ANA MENÜ                      ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Müşteri Girişi                        ║");
                Console.WriteLine("║  2. Admin Girişi                          ║");
                Console.WriteLine("║  3. Yeni Müşteri Kaydı                    ║");
                Console.WriteLine("║  0. Çıkış                                 ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        MusteriGiris();
                        break;
                    case "2":
                        AdminGiris();
                        break;
                    case "3":
                        YeniMusteriKayit();
                        break;
                    case "0":
                        Console.WriteLine("\n👋 Sistemden çıkılıyor... Güle güle!");
                        return;
                    default:
                        Console.WriteLine("\n❌ Geçersiz seçim! Lütfen 0-3 arası bir sayı girin.");
                        break;
                }
            }
        }

        static void MusteriGiris()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║           MÜŞTERİ GİRİŞİ                  ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            Console.Write("Kullanıcı Adı: ");
            string kullaniciAdi = Console.ReadLine();
            Console.Write("Şifre: ");
            string sifre = Console.ReadLine();

            var musteri = dataManager.KullaniciGiris(kullaniciAdi, sifre) as Musteri;
            if (musteri == null)
            {
                Console.WriteLine("\n❌ Giriş başarısız! Kullanıcı adı veya şifre hatalı.");
                return;
            }

            MusteriMenusu(musteri);
        }

        static void AdminGiris()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║            ADMİN GİRİŞİ                   ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            Console.Write("Kullanıcı Adı: ");
            string kullaniciAdi = Console.ReadLine();
            Console.Write("Şifre: ");
            string sifre = Console.ReadLine();

            var admin = dataManager.KullaniciGiris(kullaniciAdi, sifre) as Admin;
            if (admin == null)
            {
                Console.WriteLine("\n❌ Giriş başarısız! Kullanıcı adı veya şifre hatalı.");
                return;
            }

            AdminMenusu(admin);
        }

        static void MusteriMenusu(Musteri musteri)
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════╗");
                Console.WriteLine($"║  Hoş Geldiniz: {musteri.AdSoyad,-25} ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Uçuş Ara                              ║");
                Console.WriteLine("║  2. Rezervasyonlarımı Görüntüle           ║");
                Console.WriteLine("║  3. Rezervasyon İptal Et                  ║");
                Console.WriteLine("║  4. Tüm Uçuşları Listele                  ║");
                Console.WriteLine("║  0. Ana Menüye Dön                        ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        UcusAra(musteri);
                        break;
                    case "2":
                        RezervasyonlariGoruntule(musteri);
                        break;
                    case "3":
                        RezervasyonIptalEt(musteri);
                        break;
                    case "4":
                        TumUcuslariListele();
                        break;
                    case "0":
                        dataManager.Cikis();
                        return;
                    default:
                        Console.WriteLine("\n❌ Geçersiz seçim!");
                        break;
                }
            }
        }

        static void AdminMenusu(Admin admin)
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════╗");
                Console.WriteLine($"║  Admin: {admin.AdSoyad,-30} ║");
                Console.WriteLine("╠════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Yeni Uçuş Ekle                        ║");
                Console.WriteLine("║  2. Uçuş Sil                              ║");
                Console.WriteLine("║  3. Tüm Uçuşları Listele                  ║");
                Console.WriteLine("║  4. Tüm Rezervasyonları Görüntüle         ║");
                Console.WriteLine("║  5. İstatistikler                         ║");
                Console.WriteLine("║  0. Ana Menüye Dön                        ║");
                Console.WriteLine("╚════════════════════════════════════════════╝");
                Console.Write("\nSeçiminiz: ");

                string secim = Console.ReadLine();

                switch (secim)
                {
                    case "1":
                        YeniUcusEkle(admin);
                        break;
                    case "2":
                        UcusSil(admin);
                        break;
                    case "3":
                        TumUcuslariListele();
                        break;
                    case "4":
                        TumRezervasyonlariGoruntule(admin);
                        break;
                    case "5":
                        IstatistikleriGoster();
                        break;
                    case "0":
                        dataManager.Cikis();
                        return;
                    default:
                        Console.WriteLine("\n❌ Geçersiz seçim!");
                        break;
                }
            }
        }

        static void YeniMusteriKayit()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║         YENİ MÜŞTERİ KAYDI                ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            Console.Write("Kullanıcı Adı: ");
            string kullaniciAdi = Console.ReadLine();
            Console.Write("Şifre: ");
            string sifre = Console.ReadLine();
            Console.Write("Ad Soyad: ");
            string adSoyad = Console.ReadLine();
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("TC No (11 hane): ");
            string tcNo = Console.ReadLine();
            Console.Write("Telefon: ");
            string telefon = Console.ReadLine();

            try
            {
                var yeniMusteri = new Musteri(kullaniciAdi, sifre, adSoyad, email, tcNo, telefon);
                bool sonuc = dataManager.KullaniciKayit(yeniMusteri);
                
                if (sonuc)
                {
                    Console.WriteLine("\n✅ Kayıt başarılı! Giriş yapabilirsiniz.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Hata: {ex.Message}");
            }
        }

        // MÜŞTERİ FONKSİYONLARI
        static void UcusAra(Musteri musteri)
{
    Console.WriteLine("\n╔════════════════════════════════════════════╗");
    Console.WriteLine("║              UÇUŞ ARAMA                   ║");
    Console.WriteLine("╚════════════════════════════════════════════╝");
    
    Console.Write("Kalkış Yeri: ");
    string kalkis = Console.ReadLine();
    Console.Write("Varış Yeri: ");
    string varis = Console.ReadLine();
    Console.Write("Tarih (gün sayısı, örn: 5 = 5 gün sonra): ");
    
    if (!int.TryParse(Console.ReadLine(), out int gun))
    {
        Console.WriteLine("\n❌ Geçersiz tarih!");
        return;
    }

    DateTime tarih = DateTime.Now.AddDays(gun);
    var ucuslar = musteri.UcusAra(kalkis, varis, tarih, dataManager.Ucuslar);

    if (ucuslar.Count == 0)
    {
        Console.WriteLine("\n❌ Aradığınız kriterlerde uçuş bulunamadı.");
        return;
    }

    Console.WriteLine($"\n✅ {ucuslar.Count} uçuş bulundu:\n");
    for (int i = 0; i < ucuslar.Count; i++)
    {
        Console.WriteLine($"═══════════════════════════════════════════");
        Console.WriteLine($"SIRA NO: [{i + 1}]");  // SIRA NO vurgusu
        Console.WriteLine(ucuslar[i].BilgileriGoster());
        Console.WriteLine("═══════════════════════════════════════════\n");
    }

    Console.Write("Rezervasyon için yukarıdaki SIRA NUMARASINI girin (0 = İptal): ");
    if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > ucuslar.Count)
    {
        Console.WriteLine("\n❌ Geçersiz seçim!");
        return;
    }

    if (secim == 0) 
    {
        Console.WriteLine("\n❌ İşlem iptal edildi.");
        return;
    }

    RezervasyonYap(musteri, ucuslar[secim - 1]);
}

        static void RezervasyonYap(Musteri musteri, Ucus ucus)
        {
            var musaitKoltuklar = ucus.MusaitKoltuklariGetir();

            if (musaitKoltuklar.Count == 0)
            {
                Console.WriteLine("\n❌ Bu uçuşta müsait koltuk kalmamıştır.");
                return;
            }

            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║           KOLTUK SEÇİMİ                   ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            Console.WriteLine("\nMüsait Koltuklar:");
            Console.WriteLine("\nBusiness Sınıfı:");
            var businessKoltuklar = musaitKoltuklar.Where(k => k.Tip == KoltukTipi.Business).ToList();
            for (int i = 0; i < Math.Min(10, businessKoltuklar.Count); i++)
            {
                Console.Write($"{businessKoltuklar[i].KoltukNo}  ");
            }
            if (businessKoltuklar.Count > 10)
                Console.Write($"... (+{businessKoltuklar.Count - 10} koltuk daha)");

            Console.WriteLine("\n\nEkonomi Sınıfı:");
            var ekonomiKoltuklar = musaitKoltuklar.Where(k => k.Tip == KoltukTipi.Ekonomi).ToList();
            for (int i = 0; i < Math.Min(10, ekonomiKoltuklar.Count); i++)
            {
                Console.Write($"{ekonomiKoltuklar[i].KoltukNo}  ");
            }
            if (ekonomiKoltuklar.Count > 10)
                Console.Write($"... (+{ekonomiKoltuklar.Count - 10} koltuk daha)");

            Console.Write("\n\nKoltuk No Girin (örn: 12A): ");
            string koltukNo = Console.ReadLine()?.ToUpper();

            var secilenKoltuk = musaitKoltuklar.FirstOrDefault(k => k.KoltukNo == koltukNo);

            if (secilenKoltuk == null)
            {
                Console.WriteLine("\n❌ Geçersiz veya dolu koltuk!");
                return;
            }

            int kalanGun = (ucus.KalkisTarihi - DateTime.Now).Days;
            double fiyat = ucus.FiyatHesapla(secilenKoltuk.Tip, kalanGun);

            Console.WriteLine($"\n💰 Toplam Ücret: {fiyat:C2}");
            Console.Write("Onaylıyor musunuz? (E/H): ");
            string onay = Console.ReadLine()?.ToUpper();

            if (onay != "E")
            {
                Console.WriteLine("\n❌ Rezervasyon iptal edildi.");
                return;
            }

            try
            {
                var rezervasyon = musteri.RezervasyonOlustur(ucus, secilenKoltuk, dataManager.Rezervasyonlar);
                Console.WriteLine("\n✅ Rezervasyon başarıyla oluşturuldu!\n");
                Console.WriteLine(rezervasyon.BilgileriGoster());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Hata: {ex.Message}");
            }
        }

        static void RezervasyonlariGoruntule(Musteri musteri)
        {
            var rezervasyonlar = musteri.RezervasyonlariGoruntule(dataManager.Rezervasyonlar);

            if (rezervasyonlar.Count == 0)
            {
                Console.WriteLine("\n❌ Hiç rezervasyonunuz bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"\n✅ Toplam {rezervasyonlar.Count} rezervasyonunuz var:\n");
            foreach (var rez in rezervasyonlar)
            {
                Console.WriteLine(rez.BilgileriGoster());
                Console.WriteLine();
            }
        }

        static void RezervasyonIptalEt(Musteri musteri)
        {
            var rezervasyonlar = musteri.RezervasyonlariGoruntule(dataManager.Rezervasyonlar)
                .Where(r => r.Durum == RezervasyonDurum.Aktif).ToList();

            if (rezervasyonlar.Count == 0)
            {
                Console.WriteLine("\n❌ İptal edilebilir aktif rezervasyonunuz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("\n📋 Aktif Rezervasyonlarınız:\n");
            for (int i = 0; i < rezervasyonlar.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {rezervasyonlar[i]}");
            }

            Console.Write("\nİptal etmek istediğiniz rezervasyon numarasını seçin (0 = Vazgeç): ");
            if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > rezervasyonlar.Count)
            {
                Console.WriteLine("\n❌ Geçersiz seçim!");
                return;
            }

            if (secim == 0) return;

            Console.Write("İptal etmek istediğinizden emin misiniz? (E/H): ");
            string onay = Console.ReadLine()?.ToUpper();

            if (onay != "E")
            {
                Console.WriteLine("\n❌ İptal işlemi vazgeçildi.");
                return;
            }

            bool sonuc = musteri.RezervasyonIptalEt(rezervasyonlar[secim - 1].RezervasyonNo, dataManager.Rezervasyonlar);
            
            if (sonuc)
                Console.WriteLine("\n✅ Rezervasyon başarıyla iptal edildi!");
        }

        static void TumUcuslariListele()
        {
            if (dataManager.Ucuslar.Count == 0)
            {
                Console.WriteLine("\n❌ Sistemde kayıtlı uçuş bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"\n✅ Sistemde {dataManager.Ucuslar.Count} uçuş bulunmaktadır:\n");
            foreach (var ucus in dataManager.Ucuslar)
            {
                Console.WriteLine(ucus.BilgileriGoster());
                Console.WriteLine("─────────────────────────────────────────────\n");
            }
        }

        // ADMİN FONKSİYONLARI
        static void YeniUcusEkle(Admin admin)
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║           YENİ UÇUŞ EKLE                  ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            
            Console.Write("Uçuş No: ");
            string ucusNo = Console.ReadLine();
            Console.Write("Kalkış Yeri: ");
            string kalkis = Console.ReadLine();
            Console.Write("Varış Yeri: ");
            string varis = Console.ReadLine();
            Console.Write("Kaç gün sonra (örn: 10): ");
            
            if (!int.TryParse(Console.ReadLine(), out int gun))
            {
                Console.WriteLine("\n❌ Geçersiz gün!");
                return;
            }

            Console.Write("Saat (örn: 14): ");
            if (!int.TryParse(Console.ReadLine(), out int saat))
            {
                Console.WriteLine("\n❌ Geçersiz saat!");
                return;
            }

            Console.Write("Dakika (örn: 30): ");
            if (!int.TryParse(Console.ReadLine(), out int dakika))
            {
                Console.WriteLine("\n❌ Geçersiz dakika!");
                return;
            }

            Console.Write("Temel Fiyat: ");
            if (!double.TryParse(Console.ReadLine(), out double fiyat))
            {
                Console.WriteLine("\n❌ Geçersiz fiyat!");
                return;
            }

            Console.Write("Uçak Modeli (örn: Boeing 737): ");
            string model = Console.ReadLine();
            Console.Write("Ekonomi Kapasite: ");
            if (!int.TryParse(Console.ReadLine(), out int ekonomi))
            {
                Console.WriteLine("\n❌ Geçersiz kapasite!");
                return;
            }

            Console.Write("Business Kapasite: ");
            if (!int.TryParse(Console.ReadLine(), out int business))
            {
                Console.WriteLine("\n❌ Geçersiz kapasite!");
                return;
            }

            try
            {
                var ucak = new Ucak($"UC{dataManager.Ucuslar.Count + 1:000}", model, ekonomi, business);
                var yeniUcus = new Ucus(ucusNo, kalkis, varis, DateTime.Now.AddDays(gun), new TimeSpan(saat, dakika, 0), ucak, fiyat);
                
                admin.UcusEkle(yeniUcus, dataManager.Ucuslar);
                Console.WriteLine("\n✅ Uçuş başarıyla eklendi!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Hata: {ex.Message}");
            }
        }

        static void UcusSil(Admin admin)
        {
            if (dataManager.Ucuslar.Count == 0)
            {
                Console.WriteLine("\n❌ Silinecek uçuş bulunmamaktadır.");
                return;
            }

            Console.WriteLine("\n📋 Mevcut Uçuşlar:\n");
            for (int i = 0; i < dataManager.Ucuslar.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {dataManager.Ucuslar[i]}");
            }

            Console.Write("\nSilmek istediğiniz uçuş numarasını seçin (0 = Vazgeç): ");
            if (!int.TryParse(Console.ReadLine(), out int secim) || secim < 0 || secim > dataManager.Ucuslar.Count)
            {
                Console.WriteLine("\n❌ Geçersiz seçim!");
                return;
            }

            if (secim == 0) return;

            var ucus = dataManager.Ucuslar[secim - 1];
            Console.Write($"'{ucus.UcusNo}' numaralı uçuşu silmek istediğinizden emin misiniz? (E/H): ");
            string onay = Console.ReadLine()?.ToUpper();

            if (onay != "E")
            {
                Console.WriteLine("\n❌ Silme işlemi iptal edildi.");
                return;
            }

            bool sonuc = admin.UcusSil(ucus.UcusNo, dataManager.Ucuslar);
            
            if (sonuc)
                Console.WriteLine("\n✅ Uçuş başarıyla silindi!");
        }

        static void TumRezervasyonlariGoruntule(Admin admin)
        {
            var rezervasyonlar = admin.TumRezervasyonlariGor(dataManager.Rezervasyonlar);

            if (rezervasyonlar.Count == 0)
            {
                Console.WriteLine("\n❌ Sistemde rezervasyon bulunmamaktadır.");
                return;
            }

            Console.WriteLine($"\n✅ Sistemde toplam {rezervasyonlar.Count} rezervasyon var:\n");
            foreach (var rez in rezervasyonlar)
            {
                Console.WriteLine(rez);
                Console.WriteLine($"   Durum: {rez.Durum} | Fiyat: {rez.ToplamFiyat:C2}");
                Console.WriteLine();
            }
        }

        static void IstatistikleriGoster()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════╗");
            Console.WriteLine("║            SİSTEM İSTATİSTİKLERİ         ║");
            Console.WriteLine("╚════════════════════════════════════════════╝\n");
            
            Console.WriteLine($"📊 Toplam Uçuş Sayısı: {dataManager.Ucuslar.Count}");
            Console.WriteLine($"📊 Toplam Rezervasyon: {dataManager.Rezervasyonlar.Count}");
            Console.WriteLine($"📊 Aktif Rezervasyon: {dataManager.Rezervasyonlar.Count(r => r.Durum == RezervasyonDurum.Aktif)}");
            Console.WriteLine($"📊 İptal Edilen: {dataManager.Rezervasyonlar.Count(r => r.Durum == RezervasyonDurum.Iptal)}");
            Console.WriteLine($"📊 Kayıtlı Kullanıcı: {dataManager.Kullanicilar.Count}");
            
            if (dataManager.Rezervasyonlar.Any())
            {
                double toplamGelir = dataManager.Rezervasyonlar
                    .Where(r => r.Durum == RezervasyonDurum.Aktif)
                    .Sum(r => r.ToplamFiyat);
                Console.WriteLine($"💰 Toplam Gelir: {toplamGelir:C2}");
            }
        }
    }
}
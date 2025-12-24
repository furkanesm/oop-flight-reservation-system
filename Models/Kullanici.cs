namespace UcakRezervasyon.Models
{
    /// <summary>
    /// Tüm kullanıcılar için soyut temel sınıf (Abstraction)
    /// </summary>
    public abstract class Kullanici
    {
        // Encapsulation: Protected alanlar
        protected string kullaniciAdi;
        protected string sifre;
        protected string adSoyad;
        protected string email;

        // Properties (Encapsulation)
        public string KullaniciAdi
        {
            get { return kullaniciAdi; }
            protected set { kullaniciAdi = value; }
        }

        public string Sifre
        {
            get { return sifre; }
            protected set { sifre = value; }
        }

        public string AdSoyad
        {
            get { return adSoyad; }
            set { adSoyad = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        protected Kullanici(string kullaniciAdi, string sifre, string adSoyad, string email)
        {
            this.kullaniciAdi = kullaniciAdi;
            this.sifre = sifre;
            this.adSoyad = adSoyad;
            this.email = email;
        }

        /// <summary>
        /// Kullanıcı giriş kontrolü
        /// </summary>
        public virtual bool GirisYap(string kullaniciAdi, string sifre)
        {
            return this.kullaniciAdi == kullaniciAdi && this.sifre == sifre;
        }

        /// <summary>
        /// Çıkış işlemi
        /// </summary>
        public virtual void Logout()
        {
            Console.WriteLine($"{AdSoyad} sistemden çıkış yaptı.");
        }

        /// <summary>
        /// Polymorphism için abstract method - Alt sınıflar override etmek zorunda
        /// </summary>
        public abstract string BilgileriGoster();
    }
}
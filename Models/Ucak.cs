using System.Collections.Generic;

namespace UcakRezervasyon.Models
{
    public class Ucak
    {
        private string ucakID;
        private string model;
        private int ekonomiKapasite;
        private int businessKapasite;

        public string UcakID
        {
            get { return ucakID; }
            private set { ucakID = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int EkonomiKapasite
        {
            get { return ekonomiKapasite; }
            private set { ekonomiKapasite = value; }
        }

        public int BusinessKapasite
        {
            get { return businessKapasite; }
            private set { businessKapasite = value; }
        }

        public int Kapasite
        {
            get { return ekonomiKapasite + businessKapasite; }
        }

        public Ucak(string ucakID, string model, int ekonomiKapasite, int businessKapasite)
        {
            this.ucakID = ucakID;
            this.model = model;
            this.ekonomiKapasite = ekonomiKapasite;
            this.businessKapasite = businessKapasite;
        }

        public List<Koltuk> KoltuklariOlustur()
{
    var koltuklar = new List<Koltuk>();

    // Business koltukları (1A-1F, 2A-2F, ...)
    for (int i = 1; i <= businessKapasite / 6; i++)
    {
        koltuklar.Add(new Koltuk($"{i}A", KoltukTipi.Business));
        koltuklar.Add(new Koltuk($"{i}B", KoltukTipi.Business));
        koltuklar.Add(new Koltuk($"{i}C", KoltukTipi.Business));
        koltuklar.Add(new Koltuk($"{i}D", KoltukTipi.Business));
        koltuklar.Add(new Koltuk($"{i}E", KoltukTipi.Business));
        koltuklar.Add(new Koltuk($"{i}F", KoltukTipi.Business));
    }

    // Ekonomi koltukları (10A-10F, 11A-11F, ...)
    int baslangicSira = (businessKapasite / 6) + 1;
    for (int i = baslangicSira; i < baslangicSira + (ekonomiKapasite / 6); i++)
    {
        koltuklar.Add(new Koltuk($"{i}A", KoltukTipi.Ekonomi));
        koltuklar.Add(new Koltuk($"{i}B", KoltukTipi.Ekonomi));
        koltuklar.Add(new Koltuk($"{i}C", KoltukTipi.Ekonomi));
        koltuklar.Add(new Koltuk($"{i}D", KoltukTipi.Ekonomi));
        koltuklar.Add(new Koltuk($"{i}E", KoltukTipi.Ekonomi));
        koltuklar.Add(new Koltuk($"{i}F", KoltukTipi.Ekonomi));
    }

    return koltuklar;
}

        public override string ToString()
        {
            return $"{Model} (ID: {UcakID}) - Kapasite: {Kapasite} (Business: {BusinessKapasite}, Ekonomi: {EkonomiKapasite})";
        }
    }
}
namespace UcakRezervasyon.Models
{
    public class Koltuk
    {
        private string koltukNo;
        private KoltukTipi tip;
        private bool musaitMi;

        public string KoltukNo
        {
            get { return koltukNo; }
            private set { koltukNo = value; }
        }

        public KoltukTipi Tip
        {
            get { return tip; }
            private set { tip = value; }
        }

        public bool MusaitMi
        {
            get { return musaitMi; }
            private set { musaitMi = value; }
        }

        public Koltuk(string koltukNo, KoltukTipi tip)
        {
            this.koltukNo = koltukNo;
            this.tip = tip;
            this.musaitMi = true;
        }

        public void Rezerve()
        {
            if (!musaitMi)
            {
                throw new InvalidOperationException($"Koltuk {KoltukNo} zaten rezerve edilmiş.");
            }
            musaitMi = false;
        }

        public void IptalEt()
        {
            if (musaitMi)
            {
                throw new InvalidOperationException($"Koltuk {KoltukNo} zaten müsait.");
            }
            musaitMi = true;
        }

        public override string ToString()
        {
            string durum = musaitMi ? "Müsait" : "Dolu";
            return $"{KoltukNo} - {Tip} - {durum}";
        }
    }
}
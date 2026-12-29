using nyproje.Entities;
using System;

namespace nypproje.Entities
{
    public class YemekhaneKarti
    {
        public int KartId { get; }
        public Ogrenci Ogrenci { get; }
        public decimal Bakiye { get; private set; }

        public YemekhaneKarti(int kartId, Ogrenci ogrenci, decimal baslangicBakiye = 0)
        {
            if (ogrenci == null)
                throw new ArgumentNullException(nameof(ogrenci));
            if (baslangicBakiye < 0)
                throw new ArgumentOutOfRangeException(nameof(baslangicBakiye), "Başlangıç bakiyesi negatif olamaz.");

            KartId = kartId;
            Ogrenci = ogrenci;
            Bakiye = baslangicBakiye;
        }

        public bool BakiyeYukle(decimal tutar)
        {
            if (tutar <= 0) return false;
            Bakiye += tutar;
            return true;
        }

        public bool BakiyeDus(decimal tutar)
        {
            if (tutar <= 0 || Bakiye < tutar) return false;
            Bakiye -= tutar;
            return true;
        }
    }
}

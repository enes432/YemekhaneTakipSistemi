using nyproje.Entities;
using System;

namespace nypproje.Entities
{
    public class GecisKaydi
    {
        public int KayitId { get; }
        public Ogrenci Ogrenci { get; }
        public GunlukMenu Menu { get; }
        public DateTime GecisTarihi { get; }
        public decimal Ucret { get; }
        public bool BasariliMi { get; }

        public GecisKaydi(int kayitId, Ogrenci ogrenci, GunlukMenu menu, DateTime gecisTarihi, bool basariliMi)
        {
            KayitId = kayitId;
            Ogrenci = ogrenci ?? throw new ArgumentNullException(nameof(ogrenci));
            Menu = menu ?? throw new ArgumentNullException(nameof(menu));
            GecisTarihi = gecisTarihi;
            Ucret = menu.Ucret;
            BasariliMi = basariliMi;
        }
    }
}
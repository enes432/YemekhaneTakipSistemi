using nypproje.Entities;
using nyproje.DAL;
using nyproje.Entities;
using System;
using System.Collections.Generic;

namespace nyproje.BLL
{
    public class YemekhaneServisi
    {
        private readonly IYemekhaneDeposu _depo;

        public YemekhaneServisi(IYemekhaneDeposu depo)
        {
            _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        }

        public List<GecisKaydi> GecisleriGetir(int ogrenciId)
        {
            return _depo.GecisleriGetir(ogrenciId);
        }

        public (bool basarili, string mesaj) GecisYap(int ogrenciId, YemekhaneKarti kart, GunlukMenu menu)
        {
            if (kart == null)
                return (false, "Reddedildi: Kart bulunamadı.");

            if (menu == null)
                return (false, "Reddedildi: Menü bulunamadı.");

            if (_depo.BugunGecisYaptiMi(ogrenciId, menu.MenuId))
            {
                _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, false, null);
                return (false, "Reddedildi: Bu öğünde zaten geçiş yapılmış.");
            }

            if (!kart.BakiyeDus(menu.Ucret))
            {
                _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, false, null);
                return (false, "Reddedildi: Yetersiz bakiye.");
            }

            _depo.BakiyeGuncelle(ogrenciId, kart.Bakiye);
            _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, true, kart.Bakiye);
            return (true, $"Onaylandı. Kalan bakiye: {kart.Bakiye:C2}");
        }

        public void BakiyeYukle(int ogrenciId, YemekhaneKarti kart, decimal tutar)
        {
            if (kart == null || tutar <= 0)
                return;

            kart.BakiyeYukle(tutar);
            _depo.BakiyeGuncelle(ogrenciId, kart.Bakiye);
        }
    }
}

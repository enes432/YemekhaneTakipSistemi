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

        public YemekhaneServisi()
        {
            _depo = new YemekhaneDeposu();
        }

        public YemekhaneServisi(IYemekhaneDeposu depo)
        {
            if (depo == null)
                throw new ArgumentNullException(nameof(depo));

            _depo = depo;
        }

        public List<GecisKaydi> GecisleriGetir(int ogrenciId)
        {
            return _depo.GecisleriGetir(ogrenciId);
        }

        public bool AyniOgunGecisVarMi(int ogrenciId, GunlukMenu menu)
        {
            if (menu == null)
                return false;

            return _depo.BugunGecisYaptiMi(ogrenciId, menu.MenuId);
        }

        public (bool basarili, string mesaj) GecisYap(int ogrenciId, YemekhaneKarti kart, GunlukMenu menu)
        {
            if (kart == null || menu == null)
                return (false, "Kart veya menü bilgisi eksik.");

            if (AyniOgunGecisVarMi(ogrenciId, menu))
            {
                _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, false, null);
                return (false, "Reddedildi: Bu öğünde zaten geçiş yapılmış.");
            }

            if (!kart.BakiyeDus(menu.Ucret))
            {
                _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, false, null);
                return (false, "Reddedildi: Yetersiz bakiye.");
            }

            _depo.GecisKaydet(ogrenciId, menu.MenuId, menu.Ucret, true, kart.Bakiye);
            return (true, $"Onaylandı. Kalan bakiye: {kart.Bakiye:C2}");
        }
    }
}
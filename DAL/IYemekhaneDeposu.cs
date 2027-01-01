using nypproje.Entities;
using nyproje.Entities;
using System;
using System.Collections.Generic;

namespace nyproje.DAL
{
    public interface IYemekhaneDeposu
    {
        int OgrenciIdGetir(string ogrenciNo);
        Ogrenci OgrenciGetir(string ogrenciNo);
        YemekhaneKarti KartGetir(int ogrenciId);
        List<GunlukMenu> GunlukMenuleriGetir(DateTime tarih);
        List<GecisKaydi> GecisleriGetir(int ogrenciId);
        bool BugunGecisYaptiMi(int ogrenciId, int menuId);
        void GecisKaydet(int ogrenciId, int menuId, decimal ucret, bool basariliMi, decimal? yeniBakiye = null);
        void BakiyeGuncelle(int ogrenciId, decimal yeniBakiye);
    }
}

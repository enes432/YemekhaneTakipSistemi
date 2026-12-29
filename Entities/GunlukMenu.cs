using System;

namespace nypproje.Entities
{
    public class GunlukMenu
    {
        public int MenuId { get; }
        public DateTime Tarih { get; }
        public string OgunTuru { get; } // "Sabah", "Ogle", "Aksam"
        public string Yemekler { get; }
        public decimal Ucret { get; }

        public GunlukMenu(int menuId, DateTime tarih, string ogunTuru, string yemekler, decimal ucret)
        {
            if (ucret < 0)
                throw new ArgumentOutOfRangeException(nameof(ucret), "Menü ücreti negatif olamaz.");

            MenuId = menuId;
            Tarih = tarih.Date;
            OgunTuru = string.IsNullOrWhiteSpace(ogunTuru) ? "Ogle" : ogunTuru.Trim();
            Yemekler = string.IsNullOrWhiteSpace(yemekler) ? "-" : yemekler.Trim();
            Ucret = ucret;
        }
    }
}

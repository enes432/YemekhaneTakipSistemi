using System;

namespace nyproje.Entities
{
    public class Ogrenci
    {
        public string OgrenciNo { get; }
        public string AdSoyad { get; }
        public string Bolum { get; }

        public Ogrenci(string ogrenciNo, string adSoyad, string bolum)
        {
            if (string.IsNullOrWhiteSpace(ogrenciNo))
                throw new ArgumentException("Öğrenci numarası zorunludur.", nameof(ogrenciNo));
            if (string.IsNullOrWhiteSpace(adSoyad))
                throw new ArgumentException("Ad soyad zorunludur.", nameof(adSoyad));

            OgrenciNo = ogrenciNo.Trim();
            AdSoyad = adSoyad.Trim();
            Bolum = string.IsNullOrWhiteSpace(bolum) ? "Belirtilmedi" : bolum.Trim();
        }
    }
}
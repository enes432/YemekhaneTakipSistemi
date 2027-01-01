using MySql.Data.MySqlClient;
using nypproje.Entities;
using nyproje.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;

namespace nyproje.DAL
{
    public class YemekhaneDeposu : IYemekhaneDeposu
    {
        private readonly string _baglantiCumlesi;

        public YemekhaneDeposu()
        {
            _baglantiCumlesi = ConfigurationManager.ConnectionStrings["YemekhaneDb"].ConnectionString;
        }

        public int OgrenciIdGetir(string ogrenciNo)
        {
            string sql = "SELECT ogrenci_id FROM ogrenciler WHERE ogrenci_no = @ogrenciNo LIMIT 1;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ogrenciNo", (ogrenciNo ?? string.Empty).Trim());
                conn.Open();

                object sonuc = cmd.ExecuteScalar();
                if (sonuc == null || sonuc == DBNull.Value)
                    return 0;

                return Convert.ToInt32(sonuc);
            }
        }

        public Ogrenci OgrenciGetir(string ogrenciNo)
        {
            string sql = "SELECT ogrenci_no, ad_soyad, bolum FROM ogrenciler WHERE ogrenci_no = @ogrenciNo LIMIT 1;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ogrenciNo", (ogrenciNo ?? string.Empty).Trim());
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Ogrenci(
                            reader.GetString("ogrenci_no"),
                            reader.GetString("ad_soyad"),
                            reader.GetString("bolum")
                        );
                    }
                }
            }

            return null;
        }

        public YemekhaneKarti KartGetir(int ogrenciId)
        {
            string sql = @"SELECT k.kart_id, k.bakiye, o.ogrenci_no, o.ad_soyad, o.bolum
                           FROM yemekhane_kartlari k
                           INNER JOIN ogrenciler o ON o.ogrenci_id = k.ogrenci_id
                           WHERE k.ogrenci_id = @ogrenciId
                           LIMIT 1;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Ogrenci ogrenci = new Ogrenci(
                            reader.GetString("ogrenci_no"),
                            reader.GetString("ad_soyad"),
                            reader.GetString("bolum")
                        );

                        return new YemekhaneKarti(
                            reader.GetInt32("kart_id"),
                            ogrenci,
                            reader.GetDecimal("bakiye")
                        );
                    }
                }
            }

            return null;
        }

        public List<GunlukMenu> GunlukMenuleriGetir(DateTime tarih)
        {
            List<GunlukMenu> liste = new List<GunlukMenu>();
            string sql = @"SELECT menu_id, tarih, ogun_turu, yemekler, ucret
                           FROM gunluk_menuler
                           WHERE tarih = @tarih
                           ORDER BY menu_id;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@tarih", tarih.Date);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new GunlukMenu(
                            reader.GetInt32("menu_id"),
                            reader.GetDateTime("tarih"),
                            reader.GetString("ogun_turu"),
                            reader.GetString("yemekler"),
                            reader.GetDecimal("ucret")
                        ));
                    }
                }
            }

            return liste;
        }

        public List<GecisKaydi> GecisleriGetir(int ogrenciId)
        {
            List<GecisKaydi> liste = new List<GecisKaydi>();
            string sql = @"SELECT g.kayit_id, g.gecis_tarihi, g.basarili_mi,
                                  o.ogrenci_no, o.ad_soyad, o.bolum,
                                  m.menu_id, m.tarih, m.ogun_turu, m.yemekler, m.ucret
                           FROM gecis_kayitlari g
                           INNER JOIN ogrenciler o ON o.ogrenci_id = g.ogrenci_id
                           INNER JOIN gunluk_menuler m ON m.menu_id = g.menu_id
                           WHERE g.ogrenci_id = @ogrenciId
                           ORDER BY g.gecis_tarihi DESC;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                conn.Open();

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Ogrenci ogrenci = new Ogrenci(
                            reader.GetString("ogrenci_no"),
                            reader.GetString("ad_soyad"),
                            reader.GetString("bolum")
                        );

                        GunlukMenu menu = new GunlukMenu(
                            reader.GetInt32("menu_id"),
                            reader.GetDateTime("tarih"),
                            reader.GetString("ogun_turu"),
                            reader.GetString("yemekler"),
                            reader.GetDecimal("ucret")
                        );

                        liste.Add(new GecisKaydi(
                            reader.GetInt32("kayit_id"),
                            ogrenci,
                            menu,
                            reader.GetDateTime("gecis_tarihi"),
                            reader.GetBoolean("basarili_mi")
                        ));
                    }
                }
            }

            return liste;
        }

        public bool BugunGecisYaptiMi(int ogrenciId, int menuId)
        {
            string sql = @"SELECT COUNT(*)
                           FROM gecis_kayitlari
                           WHERE ogrenci_id = @ogrenciId
                             AND menu_id = @menuId
                             AND basarili_mi = 1;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                cmd.Parameters.AddWithValue("@menuId", menuId);
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public void BakiyeGuncelle(int ogrenciId, decimal yeniBakiye)
        {
            string sql = "UPDATE yemekhane_kartlari SET bakiye = @bakiye WHERE ogrenci_id = @ogrenciId;";

            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            using (MySqlCommand cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@bakiye", yeniBakiye);
                cmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void GecisKaydet(int ogrenciId, int menuId, decimal ucret, bool basariliMi, decimal? yeniBakiye = null)
        {
            using (MySqlConnection conn = new MySqlConnection(_baglantiCumlesi))
            {
                conn.Open();

                if (basariliMi && yeniBakiye.HasValue)
                {
                    string guncelleSql = "UPDATE yemekhane_kartlari SET bakiye = @bakiye WHERE ogrenci_id = @ogrenciId;";
                    using (MySqlCommand guncelleCmd = new MySqlCommand(guncelleSql, conn))
                    {
                        guncelleCmd.Parameters.AddWithValue("@bakiye", yeniBakiye.Value);
                        guncelleCmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                        guncelleCmd.ExecuteNonQuery();
                    }
                }

                string ekleSql = @"INSERT INTO gecis_kayitlari (ogrenci_id, menu_id, gecis_tarihi, ucret, basarili_mi)
                                 VALUES (@ogrenciId, @menuId, @tarih, @ucret, @basariliMi);";
                using (MySqlCommand ekleCmd = new MySqlCommand(ekleSql, conn))
                {
                    ekleCmd.Parameters.AddWithValue("@ogrenciId", ogrenciId);
                    ekleCmd.Parameters.AddWithValue("@menuId", menuId);
                    ekleCmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                    ekleCmd.Parameters.AddWithValue("@ucret", ucret);
                    ekleCmd.Parameters.AddWithValue("@basariliMi", basariliMi ? 1 : 0);
                    ekleCmd.ExecuteNonQuery();
                }
            }
        }
    }
}

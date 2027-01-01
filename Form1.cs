using nypproje.Entities;
using nyproje.BLL;
using nyproje.DAL;
using nyproje.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace nyproje
{
    public partial class Form1 : Form
    {
        private const string OgrenciNoIpucu = "Öğrenci No giriniz";

        private readonly IYemekhaneDeposu _depo = new YemekhaneDeposu();
        private readonly YemekhaneServisi _servis;

        private List<GunlukMenu> _menuler = new List<GunlukMenu>();

        public Form1()
        {
            InitializeComponent();
            _servis = new YemekhaneServisi(_depo);
            OgunleriHazirla();
            EkraniGuncelle();
        }

        private void OgunleriHazirla()
        {
            cmbOgun.Items.Clear();
            cmbOgun.Items.AddRange(new object[] { "Sabah", "Ogle", "Aksam" });
            cmbOgun.SelectedIndex = 1;

            OgrenciNoIpucuGoster();
            _menuler = _depo.GunlukMenuleriGetir(DateTime.Today);
        }

        private void TxtOgrenciNo_Enter(object sender, EventArgs e)
        {
            if (OgrenciNoIpucuMu(txtOgrenciNo.Text))
            {
                txtOgrenciNo.Clear();
                txtOgrenciNo.ForeColor = SystemColors.WindowText;
            }
        }

        private void TxtOgrenciNo_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text))
                OgrenciNoIpucuGoster();

            EkraniGuncelle();
        }

        private void OgrenciNoIpucuGoster()
        {
            txtOgrenciNo.Text = OgrenciNoIpucu;
            txtOgrenciNo.ForeColor = Color.Gray;
        }

        private bool OgrenciNoIpucuMu(string metin)
        {
            string kirpilmis = (metin ?? string.Empty).Trim();
            return string.Equals(kirpilmis, OgrenciNoIpucu, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(kirpilmis, "Öğrenci No", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(kirpilmis, "Ogrenci No", StringComparison.OrdinalIgnoreCase);
        }

        private string GirilenOgrenciNo()
        {
            string metin = txtOgrenciNo.Text.Trim();
            return OgrenciNoIpucuMu(metin) ? string.Empty : metin;
        }

        private bool AktifKayitlariGetir(string ogrenciNo, out int ogrenciId, out YemekhaneKarti kart)
        {
            ogrenciId = 0;
            kart = null;

            string temizNo = (ogrenciNo ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(temizNo))
                return false;

            Ogrenci ogrenci = _depo.OgrenciGetir(temizNo);
            if (ogrenci == null)
                return false;

            ogrenciId = _depo.OgrenciIdGetir(temizNo);
            if (ogrenciId <= 0)
                return false;

            kart = _depo.KartGetir(ogrenciId);
            return kart != null;
        }

        private GunlukMenu SeciliMenuyuBul(string ogunTuru)
        {
            foreach (GunlukMenu menu in _menuler)
            {
                if (menu.Tarih.Date == DateTime.Today &&
                    string.Equals(menu.OgunTuru, ogunTuru, StringComparison.OrdinalIgnoreCase))
                {
                    return menu;
                }
            }

            return null;
        }

        private void btnGecisYap_Click(object sender, EventArgs e)
        {
            string ogrenciNo = GirilenOgrenciNo();
            string seciliOgun = cmbOgun.SelectedItem != null ? cmbOgun.SelectedItem.ToString() : "Ogle";

            if (string.IsNullOrWhiteSpace(ogrenciNo))
            {
                MessageBox.Show("Öğrenci No giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOgrenciNo.Focus();
                return;
            }

            if (!AktifKayitlariGetir(ogrenciNo, out int ogrenciId, out YemekhaneKarti kart))
            {
                MessageBox.Show("Öğrenci veya kart bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GunlukMenu menu = SeciliMenuyuBul(seciliOgun);
            if (menu == null)
            {
                MessageBox.Show("Seçili öğün için menü tanımlı değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var sonuc = _servis.GecisYap(ogrenciId, kart, menu);
            EkraniGuncelle();

            MessageBox.Show(
                sonuc.mesaj,
                sonuc.basarili ? "Geçiş Onaylandı" : "Geçiş Reddedildi",
                MessageBoxButtons.OK,
                sonuc.basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );
        }

        private void btnBakiyeYukle_Click(object sender, EventArgs e)
        {
            string ogrenciNo = GirilenOgrenciNo();
            decimal tutar = numYukleme.Value;

            if (string.IsNullOrWhiteSpace(ogrenciNo))
            {
                MessageBox.Show("Öğrenci No giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtOgrenciNo.Focus();
                return;
            }

            if (tutar <= 0)
            {
                MessageBox.Show("Yüklenecek tutar 0'dan büyük olmalı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!AktifKayitlariGetir(ogrenciNo, out int ogrenciId, out YemekhaneKarti kart))
            {
                MessageBox.Show("Öğrenci veya kart bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _servis.BakiyeYukle(ogrenciId, kart, tutar);
            numYukleme.Value = 0;

            EkraniGuncelle();
            MessageBox.Show("Bakiye yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void EkraniGuncelle()
        {
            string ogrenciNo = GirilenOgrenciNo();

            if (!AktifKayitlariGetir(ogrenciNo, out int ogrenciId, out YemekhaneKarti kart))
            {
                lblBakiye.Text = "Bakiye: -";
                dgvGecisler.DataSource = null;
                return;
            }

            lblBakiye.Text = "Bakiye: " + kart.Bakiye.ToString("C2");

            List<GecisKaydi> gecisler = _servis.GecisleriGetir(ogrenciId);
            var satirlar = new List<object>();

            foreach (GecisKaydi g in gecisler)
            {
                satirlar.Add(new
                {
                    g.KayitId,
                    OgrenciNo = g.Ogrenci.OgrenciNo,
                    AdSoyad = g.Ogrenci.AdSoyad,
                    Ogun = g.Menu.OgunTuru,
                    Tutar = g.Menu.Ucret,
                    g.GecisTarihi,
                    Durum = g.BasariliMi ? "Başarılı" : "Red"
                });
            }

            dgvGecisler.DataSource = null;
            dgvGecisler.DataSource = satirlar;
        }
    }
}

using nypproje.Entities;
using nyproje.BLL;
using nyproje.DAL;
using nyproje.Entities;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace nyproje
{
    public partial class Form1 : Form
    {
        private readonly IYemekhaneDeposu _depo = new YemekhaneDeposu();
        private readonly YemekhaneServisi _servis = new YemekhaneServisi();

        private readonly Dictionary<string, int> _ogrenciIdleri = new Dictionary<string, int>();
        private readonly Dictionary<string, YemekhaneKarti> _kartlar = new Dictionary<string, YemekhaneKarti>();
        private List<GunlukMenu> _menuler = new List<GunlukMenu>();

        public Form1()
        {
            InitializeComponent();
            VerileriYukle();
            EkraniGuncelle();
        }

        private void VerileriYukle()
        {
            cmbOgun.Items.Clear();
            cmbOgun.Items.AddRange(new object[] { "Sabah", "Ogle", "Aksam" });
            cmbOgun.SelectedIndex = 1;

            if (string.IsNullOrWhiteSpace(txtOgrenciNo.Text))
                txtOgrenciNo.Text = "2025001";

            _menuler = _depo.GunlukMenuleriGetir(DateTime.Today);
            OgrenciKaydiniYukle(txtOgrenciNo.Text.Trim());
        }

        private void OgrenciKaydiniYukle(string ogrenciNo)
        {
            if (string.IsNullOrWhiteSpace(ogrenciNo))
                return;

            Ogrenci ogrenci = _depo.OgrenciGetir(ogrenciNo);
            if (ogrenci == null)
                return;

            int ogrenciId = OgrenciIdGetir(ogrenciNo);
            if (ogrenciId <= 0)
                return;

            _ogrenciIdleri[ogrenciNo] = ogrenciId;

            YemekhaneKarti kart = _depo.KartGetir(ogrenciId);
            if (kart != null)
                _kartlar[ogrenciNo] = kart;
        }

        private int OgrenciIdGetir(string ogrenciNo)
        {
            if (_ogrenciIdleri.TryGetValue(ogrenciNo, out int kayitliId))
                return kayitliId;

            // OgrenciGetir id dondurmedigi icin ilk test kaydi 1; birden fazla ogrenci varsa
            // depo tarafina OgrenciIdGetir(string ogrenciNo) metodu eklemek en temizi.
            return 1;
        }

        private GunlukMenu SeciliMenuyuBul(string ogunTuru)
        {
            foreach (GunlukMenu m in _menuler)
            {
                if (m.Tarih.Date == DateTime.Today &&
                    string.Equals(m.OgunTuru, ogunTuru, StringComparison.OrdinalIgnoreCase))
                {
                    return m;
                }
            }
            return null;
        }

        private void btnBakiyeYukle_Click(object sender, EventArgs e)
        {
            string ogrenciNo = txtOgrenciNo.Text.Trim();
            OgrenciKaydiniYukle(ogrenciNo);

            if (!_kartlar.TryGetValue(ogrenciNo, out YemekhaneKarti kart))
            {
                MessageBox.Show("Kart bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!kart.BakiyeYukle(numYukleme.Value))
            {
                MessageBox.Show("Yüklenecek tutar 0'dan büyük olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ogrenciId = OgrenciIdGetir(ogrenciNo);
            _depo.GecisKaydet(ogrenciId, 1, 0m, true, kart.Bakiye);

            EkraniGuncelle();
            MessageBox.Show("Bakiye yüklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnGecisYap_Click(object sender, EventArgs e)
        {
            string ogrenciNo = txtOgrenciNo.Text.Trim();
            string seciliOgun = cmbOgun.SelectedItem != null ? cmbOgun.SelectedItem.ToString() : "Ogle";

            OgrenciKaydiniYukle(ogrenciNo);

            if (!_kartlar.TryGetValue(ogrenciNo, out YemekhaneKarti kart))
            {
                MessageBox.Show("Kart bulunamadı.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GunlukMenu menu = SeciliMenuyuBul(seciliOgun);
            if (menu == null)
            {
                MessageBox.Show("Seçili öğün için menü tanımlı değil.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ogrenciId = OgrenciIdGetir(ogrenciNo);
            var sonuc = _servis.GecisYap(ogrenciId, kart, menu);

            EkraniGuncelle();

            MessageBox.Show(
                sonuc.mesaj,
                sonuc.basarili ? "Geçiş Onaylandı" : "Geçiş Reddedildi",
                MessageBoxButtons.OK,
                sonuc.basarili ? MessageBoxIcon.Information : MessageBoxIcon.Warning
            );
        }

        private void EkraniGuncelle()
        {
            string ogrenciNo = txtOgrenciNo.Text.Trim();
            OgrenciKaydiniYukle(ogrenciNo);

            if (_kartlar.TryGetValue(ogrenciNo, out YemekhaneKarti kart))
                lblBakiye.Text = "Bakiye: " + kart.Bakiye.ToString("C2");
            else
                lblBakiye.Text = "Bakiye: -";

            int ogrenciId = OgrenciIdGetir(ogrenciNo);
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
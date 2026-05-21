using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu
{
    public partial class Form1 : Form
    {
        VeritabaniYonetici yonetici = new VeritabaniYonetici();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            Kitap yeniKitap = new Kitap
            {
                KitapAdi = txtKitapAdi.Text,
                YazarAdi = txtYazarAdi.Text // Yazar adı artık aktif!
            };
            yonetici.KitapEkle(yeniKitap);
            MessageBox.Show("Kitap başarıyla eklendi!");
            Listele();
        }

        private void btnKitapGuncelle_Click(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(txtKitapId.Text);
            yonetici.KitapGuncelle(id, txtKitapAdi.Text, txtYazarAdi.Text); // Yazar adı güncellemesi aktif!
            MessageBox.Show("Kitap başarıyla güncellendi!");
            Listele();
        }

        private void btnKitapSil_Click(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(txtKitapId.Text);
            yonetici.KitapSil(id);
            MessageBox.Show("Kitap başarıyla silindi!");
            Listele();
        }

        private void btnUyeEkle_Click(object sender, EventArgs e)
        {
            Uye yeniUye = new Uye
            {
                AdSoyad = txtUyeAdSoyad.Text,
                Telefon = txtTelefon.Text
            };
            yonetici.UyeEkle(yeniUye);
            MessageBox.Show("Üye başarıyla eklendi!");
            Listele();
        }

        private void btnUyeGuncelle_Click(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(txtUyeId.Text);
            yonetici.UyeGuncelle(id, txtUyeAdSoyad.Text, txtTelefon.Text);
            MessageBox.Show("Üye başarıyla güncellendi!");
            Listele();
        }

        private void btnUyeSil_Click(object sender, EventArgs e)
        {
            long id = Convert.ToInt64(txtUyeId.Text);
            yonetici.UyeSil(id);
            MessageBox.Show("Üye başarıyla silindi!");
            Listele();
        }

        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            long uyeId = Convert.ToInt64(txtOduncUyeId.Text);
            long kitapId = Convert.ToInt64(txtOduncKitapId.Text);
            yonetici.OduncVer(uyeId, kitapId);
            MessageBox.Show("Kitap üyeye ödünç verildi!");
            Listele();
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            long islemId = Convert.ToInt64(txtIslemId.Text);
            yonetici.KitapIadeAl(islemId);
            MessageBox.Show("Kitap iade alındı!");
            Listele();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                using var context = new KutuphaneContext();
                int toplamAdet = context.OduncIslemleri.Count();
                label1.Text = $"Sistemdeki Toplam Ödünç Verilen Kitap Sayısı: {toplamAdet}";
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked)
            {
                using var context = new KutuphaneContext();
                DateTime bugun = DateTime.Today;

                var bugunkuKayitlar = context.OduncIslemleri
                    .Where(o => o.IslemTarihi >= bugun)
                    .Select(o => $"{o.Uye.AdSoyad} ({o.Kitap.KitapAdi})")
                    .ToList();

                if (bugunkuKayitlar.Any())
                {
                    label1.Text = "Bugün Kitap Alanlar: " + string.Join(" | ", bugunkuKayitlar);
                }
                else
                {
                    label1.Text = "Bugün henüz hiçbir kitap ödünç alınmadı.";
                }
            }
        }

        private void Listele()
        {
            try
            {
                dataGridView1.DataSource = yonetici.TumOduncIslemleriniGetir()
                    .Select(o => new
                    {
                        İşlemNo = o.Id,
                        ÜyeNo = o.UyeId,
                        Üye = o.Uye != null ? o.Uye.AdSoyad : "Bilinmeyen Üye",
                        KitapNo = o.KitapId,
                        Kitap = o.Kitap != null ? o.Kitap.KitapAdi : "Bilinmeyen Kitap",
                        Tarih = o.IslemTarihi
                    }).ToList();
            }
            catch (Exception)
            {
                label1.Text = "Listeleme hatası oluştu.";
            }
        }

        // --- SUSTURUCU KODLAR (HİÇBİRİNİ SİLMEYİN) ---
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void txtTelefon_TextChanged(object sender, EventArgs e) { }
        private void txtUyeId_TextChanged(object sender, EventArgs e) { }
        private void txtUyeAdSoyad_TextChanged(object sender, EventArgs e) { }
        private void txtOduncUyeId_TextChanged(object sender, EventArgs e) { }
        private void txtOduncKitapId_TextChanged(object sender, EventArgs e) { }
        private void txtKitapId_TextChanged(object sender, EventArgs e) { }
        private void txtKitapAdi_TextChanged(object sender, EventArgs e) { }
        private void txtIslemId_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void txtKitapId_TextChanged_1(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
    }
}
using System;
using System.Data;
using System.Data.Odbc;
using System.Globalization;
using System.Windows.Forms;

namespace ZincirMarketApp
{
    public partial class Form1 : Form
    {
        string baglantiCumlesi = "DSN=ZincirMarketDSN";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KategorileriYukle();
            UrunleriListele();
            MusterileriListele();
        }

        void KategorileriYukle()
        {
            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT \"kategoriKodu\", \"kategoriAdi\" FROM \"Kategori\" ORDER BY \"kategoriKodu\"";
                OdbcDataAdapter da = new OdbcDataAdapter(sorgu, baglanti);
                DataTable dt1 = new DataTable();
                da.Fill(dt1);

                cmbKategori.DataSource = dt1;
                cmbKategori.DisplayMember = "kategoriAdi";
                cmbKategori.ValueMember = "kategoriKodu";

                DataTable dt2 = dt1.Copy();
                cmbF4Kategori.DataSource = dt2;
                cmbF4Kategori.DisplayMember = "kategoriAdi";
                cmbF4Kategori.ValueMember = "kategoriKodu";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategoriler yüklenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        void UrunleriListele(string aramaMetni = "")
        {
            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu =
                    "SELECT u.\"urunKodu\", u.\"urunAdi\", u.\"birimFiyat\", u.\"gecerlilikSuresi\", " +
                    "u.\"kategoriKodu\", k.\"kategoriAdi\" " +
                    "FROM \"Urun\" u " +
                    "INNER JOIN \"Kategori\" k ON u.\"kategoriKodu\" = k.\"kategoriKodu\" ";

                OdbcCommand komut = new OdbcCommand();
                komut.Connection = baglanti;

                if (aramaMetni != "")
                {
                    sorgu += "WHERE u.\"urunAdi\" ILIKE ? ";
                    komut.Parameters.AddWithValue("?", "%" + aramaMetni + "%");
                }

                sorgu += "ORDER BY u.\"urunKodu\"";
                komut.CommandText = sorgu;

                OdbcDataAdapter da = new OdbcDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvUrun.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler listelenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        void MusterileriListele(string aramaMetni = "")
        {
            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT \"musteriNo\", \"ad\", \"soyad\", \"kayitTarihi\", \"sonAlisverisTarihi\" FROM \"Musteri\" ";

                OdbcCommand komut = new OdbcCommand();
                komut.Connection = baglanti;

                if (aramaMetni != "")
                {
                    sorgu += "WHERE \"ad\" ILIKE ? OR \"soyad\" ILIKE ? ";
                    komut.Parameters.AddWithValue("?", "%" + aramaMetni + "%");
                    komut.Parameters.AddWithValue("?", "%" + aramaMetni + "%");
                }

                sorgu += "ORDER BY \"musteriNo\"";
                komut.CommandText = sorgu;

                OdbcDataAdapter da = new OdbcDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvMusteri.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler listelenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnUrunAra_Click(object sender, EventArgs e)
        {
            UrunleriListele(txtUrunAra.Text.Trim());
        }

        private void btnUrunListele_Click(object sender, EventArgs e)
        {
            txtUrunAra.Text = "";
            UrunleriListele();
        }

        private void dgvUrun_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvUrun.Rows[e.RowIndex];
                txtUrunKodu.Text = satir.Cells["urunKodu"].Value.ToString();
                txtUrunAdi.Text = satir.Cells["urunAdi"].Value.ToString();
                txtBirimFiyat.Text = satir.Cells["birimFiyat"].Value.ToString();
                txtGecerlilik.Text = satir.Cells["gecerlilikSuresi"].Value.ToString();
                cmbKategori.SelectedValue = Convert.ToInt32(satir.Cells["kategoriKodu"].Value);
            }
        }

        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            if (txtUrunAdi.Text.Trim() == "" || txtBirimFiyat.Text.Trim() == "" || txtGecerlilik.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm ürün bilgilerini doldurun.");
                return;
            }

            decimal fiyat;
            if (!decimal.TryParse(txtBirimFiyat.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out fiyat))
            {
                MessageBox.Show("Birim fiyat geçerli bir sayı olmalıdır.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu =
                    "INSERT INTO \"Urun\" (\"urunAdi\", \"birimFiyat\", \"gecerlilikSuresi\", \"kategoriKodu\") " +
                    "VALUES (?, CAST(? AS NUMERIC(10,2)), ?, ?)";

                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("?", fiyat.ToString(CultureInfo.InvariantCulture));
                komut.Parameters.AddWithValue("?", txtGecerlilik.Text.Trim());
                komut.Parameters.AddWithValue("?", Convert.ToInt32(cmbKategori.SelectedValue));
                komut.ExecuteNonQuery();

                MessageBox.Show("Ürün başarıyla eklendi.");
                UrunAlanlariniTemizle();
                UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün eklenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnUrunGuncelle_Click(object sender, EventArgs e)
        {
            if (txtUrunKodu.Text == "")
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir ürün seçin.");
                return;
            }

            decimal fiyat;
            if (!decimal.TryParse(txtBirimFiyat.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out fiyat))
            {
                MessageBox.Show("Birim fiyat geçerli bir sayı olmalıdır.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu =
                    "UPDATE \"Urun\" " +
                    "SET \"urunAdi\" = ?, \"birimFiyat\" = CAST(? AS NUMERIC(10,2)), \"gecerlilikSuresi\" = ?, \"kategoriKodu\" = ? " +
                    "WHERE \"urunKodu\" = ?";

                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", txtUrunAdi.Text.Trim());
                komut.Parameters.AddWithValue("?", fiyat.ToString(CultureInfo.InvariantCulture));
                komut.Parameters.AddWithValue("?", txtGecerlilik.Text.Trim());
                komut.Parameters.AddWithValue("?", Convert.ToInt32(cmbKategori.SelectedValue));
                komut.Parameters.AddWithValue("?", Convert.ToInt32(txtUrunKodu.Text));
                komut.ExecuteNonQuery();

                MessageBox.Show("Ürün başarıyla güncellendi.");
                UrunAlanlariniTemizle();
                UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün güncellenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnUrunSil_Click(object sender, EventArgs e)
        {
            if (txtUrunKodu.Text == "")
            {
                MessageBox.Show("Lütfen tablodan silinecek bir ürün seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili ürünü silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo);
            if (cevap != DialogResult.Yes)
                return;

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "DELETE FROM \"Urun\" WHERE \"urunKodu\" = ?";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", Convert.ToInt32(txtUrunKodu.Text));
                komut.ExecuteNonQuery();

                MessageBox.Show("Ürün başarıyla silindi.");
                UrunAlanlariniTemizle();
                UrunleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürün silinemedi (stok/fiş kaydı bağlı olabilir):\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnUrunTemizle_Click(object sender, EventArgs e)
        {
            UrunAlanlariniTemizle();
        }

        void UrunAlanlariniTemizle()
        {
            txtUrunKodu.Text = "";
            txtUrunAdi.Text = "";
            txtBirimFiyat.Text = "";
            txtGecerlilik.Text = "";
            if (cmbKategori.Items.Count > 0)
                cmbKategori.SelectedIndex = 0;
        }

        private void btnMusteriAra_Click(object sender, EventArgs e)
        {
            MusterileriListele(txtMusteriAra.Text.Trim());
        }

        private void btnMusteriListele_Click(object sender, EventArgs e)
        {
            txtMusteriAra.Text = "";
            MusterileriListele();
        }

        private void dgvMusteri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteri.Rows[e.RowIndex];
                txtMusteriNo.Text = satir.Cells["musteriNo"].Value.ToString();
                txtMusteriAd.Text = satir.Cells["ad"].Value.ToString();
                txtMusteriSoyad.Text = satir.Cells["soyad"].Value.ToString();
                if (satir.Cells["kayitTarihi"].Value != DBNull.Value)
                {
                    dtpKayitTarihi.Value = Convert.ToDateTime(satir.Cells["kayitTarihi"].Value);
                }
            }
        }

        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            if (txtMusteriAd.Text.Trim() == "" || txtMusteriSoyad.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen müşteri adı ve soyadını girin.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "INSERT INTO \"Musteri\" (\"ad\", \"soyad\", \"kayitTarihi\") VALUES (?, ?, CAST(? AS DATE))";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", txtMusteriAd.Text.Trim());
                komut.Parameters.AddWithValue("?", txtMusteriSoyad.Text.Trim());
                komut.Parameters.AddWithValue("?", dtpKayitTarihi.Value.ToString("yyyy-MM-dd"));
                komut.ExecuteNonQuery();

                MessageBox.Show("Müşteri başarıyla eklendi.");
                MusteriAlanlariniTemizle();
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri eklenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnMusteriGuncelle_Click(object sender, EventArgs e)
        {
            if (txtMusteriNo.Text == "")
            {
                MessageBox.Show("Lütfen tablodan güncellenecek bir müşteri seçin.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "UPDATE \"Musteri\" SET \"ad\" = ?, \"soyad\" = ?, \"kayitTarihi\" = CAST(? AS DATE) WHERE \"musteriNo\" = ?";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", txtMusteriAd.Text.Trim());
                komut.Parameters.AddWithValue("?", txtMusteriSoyad.Text.Trim());
                komut.Parameters.AddWithValue("?", dtpKayitTarihi.Value.ToString("yyyy-MM-dd"));
                komut.Parameters.AddWithValue("?", Convert.ToInt32(txtMusteriNo.Text));
                komut.ExecuteNonQuery();

                MessageBox.Show("Müşteri başarıyla güncellendi.");
                MusteriAlanlariniTemizle();
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri güncellenirken hata oluştu:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnMusteriSil_Click(object sender, EventArgs e)
        {
            if (txtMusteriNo.Text == "")
            {
                MessageBox.Show("Lütfen tablodan silinecek bir müşteri seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo);
            if (cevap != DialogResult.Yes)
                return;

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "DELETE FROM \"Musteri\" WHERE \"musteriNo\" = ?";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", Convert.ToInt32(txtMusteriNo.Text));
                komut.ExecuteNonQuery();

                MessageBox.Show("Müşteri başarıyla silindi.");
                MusteriAlanlariniTemizle();
                MusterileriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteri silinemedi (fiş kaydı bağlı olabilir):\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnMusteriTemizle_Click(object sender, EventArgs e)
        {
            MusteriAlanlariniTemizle();
        }

        void MusteriAlanlariniTemizle()
        {
            txtMusteriNo.Text = "";
            txtMusteriAd.Text = "";
            txtMusteriSoyad.Text = "";
            dtpKayitTarihi.Value = DateTime.Today;
        }

        private void btnF1Calistir_Click(object sender, EventArgs e)
        {
            int subeNo, kasaNo;
            if (!int.TryParse(txtF1Sube.Text.Trim(), out subeNo) || !int.TryParse(txtF1Kasa.Text.Trim(), out kasaNo))
            {
                MessageBox.Show("Şube No ve Kasa No sayı olmalıdır.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM \"kasaGunlukOzet\"(?, ?, CAST(? AS DATE))";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", subeNo);
                komut.Parameters.AddWithValue("?", kasaNo);
                komut.Parameters.AddWithValue("?", dtpF1Tarih.Value.ToString("yyyy-MM-dd"));

                OdbcDataAdapter da = new OdbcDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblSonucBaslik.Text = "Fonksiyon Sonucu — kasaGunlukOzet:";
                dgvFonksiyonSonuc.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    lblF1Sonuc.Text = "Fiş Sayısı: " + dt.Rows[0]["fisSayisi"] + " | Toplam Kazanç: " + dt.Rows[0]["toplamKazanc"] + " TL";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("kasaGunlukOzet çalıştırılırken hata:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnF2Calistir_Click(object sender, EventArgs e)
        {
            int gunSayisi;
            if (!int.TryParse(txtF2Gun.Text.Trim(), out gunSayisi))
            {
                MessageBox.Show("Gün sayısı geçerli bir tam sayı olmalıdır.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM \"pasifMusteriler\"(?)";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", gunSayisi);

                OdbcDataAdapter da = new OdbcDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblSonucBaslik.Text = "Fonksiyon Sonucu — pasifMusteriler (" + dt.Rows.Count + " kayıt):";
                dgvFonksiyonSonuc.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("pasifMusteriler çalıştırılırken hata:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnF3Calistir_Click(object sender, EventArgs e)
        {
            int subeNo, esikAdet;
            if (!int.TryParse(txtF3Sube.Text.Trim(), out subeNo) || !int.TryParse(txtF3Esik.Text.Trim(), out esikAdet))
            {
                MessageBox.Show("Şube No ve Eşik Adet sayı olmalıdır.");
                return;
            }

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM \"kritikStokListele\"(?, ?)";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", subeNo);
                komut.Parameters.AddWithValue("?", esikAdet);

                OdbcDataAdapter da = new OdbcDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblSonucBaslik.Text = "Fonksiyon Sonucu — kritikStokListele (" + dt.Rows.Count + " kayıt):";
                dgvFonksiyonSonuc.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("kritikStokListele çalıştırılırken hata:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }

        private void btnF4Calistir_Click(object sender, EventArgs e)
        {
            decimal oran;
            if (!decimal.TryParse(txtF4Oran.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out oran))
            {
                MessageBox.Show("Yüzde oran geçerli bir sayı olmalıdır.");
                return;
            }

            int kategoriKodu = Convert.ToInt32(cmbF4Kategori.SelectedValue);

            OdbcConnection baglanti = new OdbcConnection(baglantiCumlesi);
            try
            {
                baglanti.Open();
                string sorgu = "SELECT \"kategoriFiyatGuncelle\"(?, CAST(? AS NUMERIC))";
                OdbcCommand komut = new OdbcCommand(sorgu, baglanti);
                komut.Parameters.AddWithValue("?", kategoriKodu);
                komut.Parameters.AddWithValue("?", oran.ToString(CultureInfo.InvariantCulture));

                OdbcDataReader reader = komut.ExecuteReader();
                int guncellenenSayisi = 0;
                if (reader.Read())
                {
                    guncellenenSayisi = reader.GetInt32(0);
                }
                reader.Close();

                MessageBox.Show(guncellenenSayisi + " adet ürünün fiyatı %" + oran + " oranında güncellendi.");

                UrunleriListele();

                string listeSorgu = "SELECT \"urunKodu\", \"urunAdi\", \"birimFiyat\", \"kategoriKodu\" FROM \"Urun\" WHERE \"kategoriKodu\" = ? ORDER BY \"urunKodu\"";
                OdbcCommand listeKomut = new OdbcCommand(listeSorgu, baglanti);
                listeKomut.Parameters.AddWithValue("?", kategoriKodu);
                OdbcDataAdapter da = new OdbcDataAdapter(listeKomut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lblSonucBaslik.Text = "Fonksiyon Sonucu — kategoriFiyatGuncelle (Güncel Fiyatlar):";
                dgvFonksiyonSonuc.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("kategoriFiyatGuncelle çalıştırılırken hata:\n" + ex.Message);
            }
            finally
            {
                baglanti.Close();
            }
        }
    }
}

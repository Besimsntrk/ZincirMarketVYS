using System;
using System.Drawing;
using System.Windows.Forms;

namespace ZincirMarketApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TabControl tabControl1;
        private TabPage tabUrun;
        private TabPage tabMusteri;
        private TabPage tabFonksiyonlar;

        private Label lblUrunAra;
        private TextBox txtUrunAra;
        private Button btnUrunAra;
        private Button btnUrunListele;
        private DataGridView dgvUrun;
        private GroupBox grpUrunForm;
        private Label lblUrunKodu;
        private TextBox txtUrunKodu;
        private Label lblUrunAdi;
        private TextBox txtUrunAdi;
        private Label lblBirimFiyat;
        private TextBox txtBirimFiyat;
        private Label lblGecerlilik;
        private TextBox txtGecerlilik;
        private Label lblKategori;
        private ComboBox cmbKategori;
        private Button btnUrunEkle;
        private Button btnUrunGuncelle;
        private Button btnUrunSil;
        private Button btnUrunTemizle;

        private Label lblMusteriAra;
        private TextBox txtMusteriAra;
        private Button btnMusteriAra;
        private Button btnMusteriListele;
        private DataGridView dgvMusteri;
        private GroupBox grpMusteriForm;
        private Label lblMusteriNo;
        private TextBox txtMusteriNo;
        private Label lblMusteriAd;
        private TextBox txtMusteriAd;
        private Label lblMusteriSoyad;
        private TextBox txtMusteriSoyad;
        private Label lblKayitTarihi;
        private DateTimePicker dtpKayitTarihi;
        private Button btnMusteriEkle;
        private Button btnMusteriGuncelle;
        private Button btnMusteriSil;
        private Button btnMusteriTemizle;

        private GroupBox grpFonk1;
        private Label lblF1Sube;
        private TextBox txtF1Sube;
        private Label lblF1Kasa;
        private TextBox txtF1Kasa;
        private Label lblF1Tarih;
        private DateTimePicker dtpF1Tarih;
        private Button btnF1Calistir;
        private Label lblF1Sonuc;

        private GroupBox grpFonk2;
        private Label lblF2Gun;
        private TextBox txtF2Gun;
        private Button btnF2Calistir;
        private Label lblF2Aciklama;

        private GroupBox grpFonk3;
        private Label lblF3Sube;
        private TextBox txtF3Sube;
        private Label lblF3Esik;
        private TextBox txtF3Esik;
        private Button btnF3Calistir;

        private GroupBox grpFonk4;
        private Label lblF4Kat;
        private ComboBox cmbF4Kategori;
        private Label lblF4Oran;
        private TextBox txtF4Oran;
        private Button btnF4Calistir;
        private Label lblF4Not;

        private Label lblSonucBaslik;
        private DataGridView dgvFonksiyonSonuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new TabControl();
            this.tabUrun = new TabPage();
            this.tabMusteri = new TabPage();
            this.tabFonksiyonlar = new TabPage();

            this.lblUrunAra = new Label();
            this.txtUrunAra = new TextBox();
            this.btnUrunAra = new Button();
            this.btnUrunListele = new Button();
            this.dgvUrun = new DataGridView();
            this.grpUrunForm = new GroupBox();
            this.lblUrunKodu = new Label();
            this.txtUrunKodu = new TextBox();
            this.lblUrunAdi = new Label();
            this.txtUrunAdi = new TextBox();
            this.lblBirimFiyat = new Label();
            this.txtBirimFiyat = new TextBox();
            this.lblGecerlilik = new Label();
            this.txtGecerlilik = new TextBox();
            this.lblKategori = new Label();
            this.cmbKategori = new ComboBox();
            this.btnUrunEkle = new Button();
            this.btnUrunGuncelle = new Button();
            this.btnUrunSil = new Button();
            this.btnUrunTemizle = new Button();

            this.lblMusteriAra = new Label();
            this.txtMusteriAra = new TextBox();
            this.btnMusteriAra = new Button();
            this.btnMusteriListele = new Button();
            this.dgvMusteri = new DataGridView();
            this.grpMusteriForm = new GroupBox();
            this.lblMusteriNo = new Label();
            this.txtMusteriNo = new TextBox();
            this.lblMusteriAd = new Label();
            this.txtMusteriAd = new TextBox();
            this.lblMusteriSoyad = new Label();
            this.txtMusteriSoyad = new TextBox();
            this.lblKayitTarihi = new Label();
            this.dtpKayitTarihi = new DateTimePicker();
            this.btnMusteriEkle = new Button();
            this.btnMusteriGuncelle = new Button();
            this.btnMusteriSil = new Button();
            this.btnMusteriTemizle = new Button();

            this.grpFonk1 = new GroupBox();
            this.lblF1Sube = new Label();
            this.txtF1Sube = new TextBox();
            this.lblF1Kasa = new Label();
            this.txtF1Kasa = new TextBox();
            this.lblF1Tarih = new Label();
            this.dtpF1Tarih = new DateTimePicker();
            this.btnF1Calistir = new Button();
            this.lblF1Sonuc = new Label();

            this.grpFonk2 = new GroupBox();
            this.lblF2Gun = new Label();
            this.txtF2Gun = new TextBox();
            this.btnF2Calistir = new Button();
            this.lblF2Aciklama = new Label();

            this.grpFonk3 = new GroupBox();
            this.lblF3Sube = new Label();
            this.txtF3Sube = new TextBox();
            this.lblF3Esik = new Label();
            this.txtF3Esik = new TextBox();
            this.btnF3Calistir = new Button();

            this.grpFonk4 = new GroupBox();
            this.lblF4Kat = new Label();
            this.cmbF4Kategori = new ComboBox();
            this.lblF4Oran = new Label();
            this.txtF4Oran = new TextBox();
            this.btnF4Calistir = new Button();
            this.lblF4Not = new Label();

            this.lblSonucBaslik = new Label();
            this.dgvFonksiyonSonuc = new DataGridView();

            this.SuspendLayout();

            this.tabControl1.Location = new Point(10, 10);
            this.tabControl1.Size = new Size(880, 580);
            this.tabControl1.Controls.Add(this.tabUrun);
            this.tabControl1.Controls.Add(this.tabMusteri);
            this.tabControl1.Controls.Add(this.tabFonksiyonlar);

            this.tabUrun.Text = "Ürün İşlemleri";
            this.tabUrun.UseVisualStyleBackColor = true;

            this.lblUrunAra.Text = "Ürün Adı Ara:";
            this.lblUrunAra.Location = new Point(15, 19);
            this.lblUrunAra.AutoSize = true;

            this.txtUrunAra.Location = new Point(105, 16);
            this.txtUrunAra.Size = new Size(240, 23);

            this.btnUrunAra.Text = "Ara";
            this.btnUrunAra.Location = new Point(355, 15);
            this.btnUrunAra.Size = new Size(90, 26);
            this.btnUrunAra.Click += new EventHandler(this.btnUrunAra_Click);

            this.btnUrunListele.Text = "Tümünü Listele";
            this.btnUrunListele.Location = new Point(455, 15);
            this.btnUrunListele.Size = new Size(115, 26);
            this.btnUrunListele.Click += new EventHandler(this.btnUrunListele_Click);

            this.dgvUrun.Location = new Point(15, 52);
            this.dgvUrun.Size = new Size(840, 300);
            this.dgvUrun.ReadOnly = true;
            this.dgvUrun.AllowUserToAddRows = false;
            this.dgvUrun.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUrun.MultiSelect = false;
            this.dgvUrun.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUrun.CellClick += new DataGridViewCellEventHandler(this.dgvUrun_CellClick);

            this.grpUrunForm.Text = "Ürün Bilgileri";
            this.grpUrunForm.Location = new Point(15, 365);
            this.grpUrunForm.Size = new Size(840, 170);

            this.lblUrunKodu.Text = "Ürün Kodu:";
            this.lblUrunKodu.Location = new Point(15, 31);
            this.lblUrunKodu.AutoSize = true;

            this.txtUrunKodu.Location = new Point(105, 28);
            this.txtUrunKodu.Size = new Size(95, 23);
            this.txtUrunKodu.ReadOnly = true;

            this.lblUrunAdi.Text = "Ürün Adı:";
            this.lblUrunAdi.Location = new Point(225, 31);
            this.lblUrunAdi.AutoSize = true;

            this.txtUrunAdi.Location = new Point(295, 28);
            this.txtUrunAdi.Size = new Size(240, 23);

            this.lblBirimFiyat.Text = "Birim Fiyat:";
            this.lblBirimFiyat.Location = new Point(560, 31);
            this.lblBirimFiyat.AutoSize = true;

            this.txtBirimFiyat.Location = new Point(645, 28);
            this.txtBirimFiyat.Size = new Size(170, 23);

            this.lblGecerlilik.Text = "Geçerlilik:";
            this.lblGecerlilik.Location = new Point(15, 71);
            this.lblGecerlilik.AutoSize = true;

            this.txtGecerlilik.Location = new Point(105, 68);
            this.txtGecerlilik.Size = new Size(165, 23);

            this.lblKategori.Text = "Kategori:";
            this.lblKategori.Location = new Point(295, 71);
            this.lblKategori.AutoSize = true;

            this.cmbKategori.Location = new Point(365, 68);
            this.cmbKategori.Size = new Size(240, 23);
            this.cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnUrunEkle.Text = "Ekle";
            this.btnUrunEkle.Location = new Point(15, 115);
            this.btnUrunEkle.Size = new Size(105, 32);
            this.btnUrunEkle.Click += new EventHandler(this.btnUrunEkle_Click);

            this.btnUrunGuncelle.Text = "Güncelle";
            this.btnUrunGuncelle.Location = new Point(130, 115);
            this.btnUrunGuncelle.Size = new Size(105, 32);
            this.btnUrunGuncelle.Click += new EventHandler(this.btnUrunGuncelle_Click);

            this.btnUrunSil.Text = "Sil";
            this.btnUrunSil.Location = new Point(245, 115);
            this.btnUrunSil.Size = new Size(105, 32);
            this.btnUrunSil.Click += new EventHandler(this.btnUrunSil_Click);

            this.btnUrunTemizle.Text = "Temizle";
            this.btnUrunTemizle.Location = new Point(360, 115);
            this.btnUrunTemizle.Size = new Size(105, 32);
            this.btnUrunTemizle.Click += new EventHandler(this.btnUrunTemizle_Click);

            this.grpUrunForm.Controls.Add(this.lblUrunKodu);
            this.grpUrunForm.Controls.Add(this.txtUrunKodu);
            this.grpUrunForm.Controls.Add(this.lblUrunAdi);
            this.grpUrunForm.Controls.Add(this.txtUrunAdi);
            this.grpUrunForm.Controls.Add(this.lblBirimFiyat);
            this.grpUrunForm.Controls.Add(this.txtBirimFiyat);
            this.grpUrunForm.Controls.Add(this.lblGecerlilik);
            this.grpUrunForm.Controls.Add(this.txtGecerlilik);
            this.grpUrunForm.Controls.Add(this.lblKategori);
            this.grpUrunForm.Controls.Add(this.cmbKategori);
            this.grpUrunForm.Controls.Add(this.btnUrunEkle);
            this.grpUrunForm.Controls.Add(this.btnUrunGuncelle);
            this.grpUrunForm.Controls.Add(this.btnUrunSil);
            this.grpUrunForm.Controls.Add(this.btnUrunTemizle);

            this.tabUrun.Controls.Add(this.lblUrunAra);
            this.tabUrun.Controls.Add(this.txtUrunAra);
            this.tabUrun.Controls.Add(this.btnUrunAra);
            this.tabUrun.Controls.Add(this.btnUrunListele);
            this.tabUrun.Controls.Add(this.dgvUrun);
            this.tabUrun.Controls.Add(this.grpUrunForm);

            this.tabMusteri.Text = "Müşteri İşlemleri";
            this.tabMusteri.UseVisualStyleBackColor = true;

            this.lblMusteriAra.Text = "Ad / Soyad Ara:";
            this.lblMusteriAra.Location = new Point(15, 19);
            this.lblMusteriAra.AutoSize = true;

            this.txtMusteriAra.Location = new Point(115, 16);
            this.txtMusteriAra.Size = new Size(240, 23);

            this.btnMusteriAra.Text = "Ara";
            this.btnMusteriAra.Location = new Point(365, 15);
            this.btnMusteriAra.Size = new Size(90, 26);
            this.btnMusteriAra.Click += new EventHandler(this.btnMusteriAra_Click);

            this.btnMusteriListele.Text = "Tümünü Listele";
            this.btnMusteriListele.Location = new Point(465, 15);
            this.btnMusteriListele.Size = new Size(115, 26);
            this.btnMusteriListele.Click += new EventHandler(this.btnMusteriListele_Click);

            this.dgvMusteri.Location = new Point(15, 52);
            this.dgvMusteri.Size = new Size(840, 300);
            this.dgvMusteri.ReadOnly = true;
            this.dgvMusteri.AllowUserToAddRows = false;
            this.dgvMusteri.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteri.MultiSelect = false;
            this.dgvMusteri.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteri.CellClick += new DataGridViewCellEventHandler(this.dgvMusteri_CellClick);

            this.grpMusteriForm.Text = "Müşteri Bilgileri";
            this.grpMusteriForm.Location = new Point(15, 365);
            this.grpMusteriForm.Size = new Size(840, 170);

            this.lblMusteriNo.Text = "Müşteri No:";
            this.lblMusteriNo.Location = new Point(15, 31);
            this.lblMusteriNo.AutoSize = true;

            this.txtMusteriNo.Location = new Point(105, 28);
            this.txtMusteriNo.Size = new Size(95, 23);
            this.txtMusteriNo.ReadOnly = true;

            this.lblMusteriAd.Text = "Ad:";
            this.lblMusteriAd.Location = new Point(225, 31);
            this.lblMusteriAd.AutoSize = true;

            this.txtMusteriAd.Location = new Point(260, 28);
            this.txtMusteriAd.Size = new Size(180, 23);

            this.lblMusteriSoyad.Text = "Soyad:";
            this.lblMusteriSoyad.Location = new Point(465, 31);
            this.lblMusteriSoyad.AutoSize = true;

            this.txtMusteriSoyad.Location = new Point(520, 28);
            this.txtMusteriSoyad.Size = new Size(180, 23);

            this.lblKayitTarihi.Text = "Kayıt Tarihi:";
            this.lblKayitTarihi.Location = new Point(15, 71);
            this.lblKayitTarihi.AutoSize = true;

            this.dtpKayitTarihi.Location = new Point(105, 68);
            this.dtpKayitTarihi.Size = new Size(170, 23);
            this.dtpKayitTarihi.Format = DateTimePickerFormat.Short;

            this.btnMusteriEkle.Text = "Ekle";
            this.btnMusteriEkle.Location = new Point(15, 115);
            this.btnMusteriEkle.Size = new Size(105, 32);
            this.btnMusteriEkle.Click += new EventHandler(this.btnMusteriEkle_Click);

            this.btnMusteriGuncelle.Text = "Güncelle";
            this.btnMusteriGuncelle.Location = new Point(130, 115);
            this.btnMusteriGuncelle.Size = new Size(105, 32);
            this.btnMusteriGuncelle.Click += new EventHandler(this.btnMusteriGuncelle_Click);

            this.btnMusteriSil.Text = "Sil";
            this.btnMusteriSil.Location = new Point(245, 115);
            this.btnMusteriSil.Size = new Size(105, 32);
            this.btnMusteriSil.Click += new EventHandler(this.btnMusteriSil_Click);

            this.btnMusteriTemizle.Text = "Temizle";
            this.btnMusteriTemizle.Location = new Point(360, 115);
            this.btnMusteriTemizle.Size = new Size(105, 32);
            this.btnMusteriTemizle.Click += new EventHandler(this.btnMusteriTemizle_Click);

            this.grpMusteriForm.Controls.Add(this.lblMusteriNo);
            this.grpMusteriForm.Controls.Add(this.txtMusteriNo);
            this.grpMusteriForm.Controls.Add(this.lblMusteriAd);
            this.grpMusteriForm.Controls.Add(this.txtMusteriAd);
            this.grpMusteriForm.Controls.Add(this.lblMusteriSoyad);
            this.grpMusteriForm.Controls.Add(this.txtMusteriSoyad);
            this.grpMusteriForm.Controls.Add(this.lblKayitTarihi);
            this.grpMusteriForm.Controls.Add(this.dtpKayitTarihi);
            this.grpMusteriForm.Controls.Add(this.btnMusteriEkle);
            this.grpMusteriForm.Controls.Add(this.btnMusteriGuncelle);
            this.grpMusteriForm.Controls.Add(this.btnMusteriSil);
            this.grpMusteriForm.Controls.Add(this.btnMusteriTemizle);

            this.tabMusteri.Controls.Add(this.lblMusteriAra);
            this.tabMusteri.Controls.Add(this.txtMusteriAra);
            this.tabMusteri.Controls.Add(this.btnMusteriAra);
            this.tabMusteri.Controls.Add(this.btnMusteriListele);
            this.tabMusteri.Controls.Add(this.dgvMusteri);
            this.tabMusteri.Controls.Add(this.grpMusteriForm);

            this.tabFonksiyonlar.Text = "Fonksiyonlar";
            this.tabFonksiyonlar.UseVisualStyleBackColor = true;

            this.grpFonk1.Text = "1. Kasa Günlük Özet (kasaGunlukOzet)";
            this.grpFonk1.Location = new Point(15, 12);
            this.grpFonk1.Size = new Size(412, 122);

            this.lblF1Sube.Text = "Şube No:";
            this.lblF1Sube.Location = new Point(12, 28);
            this.lblF1Sube.AutoSize = true;

            this.txtF1Sube.Location = new Point(80, 25);
            this.txtF1Sube.Size = new Size(60, 23);
            this.txtF1Sube.Text = "1";

            this.lblF1Kasa.Text = "Kasa No:";
            this.lblF1Kasa.Location = new Point(160, 28);
            this.lblF1Kasa.AutoSize = true;

            this.txtF1Kasa.Location = new Point(225, 25);
            this.txtF1Kasa.Size = new Size(60, 23);
            this.txtF1Kasa.Text = "1";

            this.lblF1Tarih.Text = "Tarih:";
            this.lblF1Tarih.Location = new Point(12, 60);
            this.lblF1Tarih.AutoSize = true;

            this.dtpF1Tarih.Location = new Point(80, 57);
            this.dtpF1Tarih.Size = new Size(140, 23);
            this.dtpF1Tarih.Format = DateTimePickerFormat.Short;
            this.dtpF1Tarih.Value = new DateTime(2026, 12, 13);

            this.btnF1Calistir.Text = "Özeti Getir";
            this.btnF1Calistir.Location = new Point(235, 55);
            this.btnF1Calistir.Size = new Size(160, 28);
            this.btnF1Calistir.Click += new EventHandler(this.btnF1Calistir_Click);

            this.lblF1Sonuc.Text = "Sonuç: -";
            this.lblF1Sonuc.Location = new Point(12, 93);
            this.lblF1Sonuc.Size = new Size(385, 20);

            this.grpFonk1.Controls.Add(this.lblF1Sube);
            this.grpFonk1.Controls.Add(this.txtF1Sube);
            this.grpFonk1.Controls.Add(this.lblF1Kasa);
            this.grpFonk1.Controls.Add(this.txtF1Kasa);
            this.grpFonk1.Controls.Add(this.lblF1Tarih);
            this.grpFonk1.Controls.Add(this.dtpF1Tarih);
            this.grpFonk1.Controls.Add(this.btnF1Calistir);
            this.grpFonk1.Controls.Add(this.lblF1Sonuc);

            this.grpFonk2.Text = "2. Pasif Müşteriler (pasifMusteriler)";
            this.grpFonk2.Location = new Point(443, 12);
            this.grpFonk2.Size = new Size(412, 122);

            this.lblF2Gun.Text = "En Az Gün Sayısı:";
            this.lblF2Gun.Location = new Point(12, 30);
            this.lblF2Gun.AutoSize = true;

            this.txtF2Gun.Location = new Point(125, 27);
            this.txtF2Gun.Size = new Size(75, 23);
            this.txtF2Gun.Text = "30";

            this.btnF2Calistir.Text = "Pasif Müşterileri Listele";
            this.btnF2Calistir.Location = new Point(215, 25);
            this.btnF2Calistir.Size = new Size(180, 28);
            this.btnF2Calistir.Click += new EventHandler(this.btnF2Calistir_Click);

            this.lblF2Aciklama.Text = "Belirtilen gün sayısı kadar alışveriş yapmayan\nveya hiç alışverişi olmayan müşterileri listeler.";
            this.lblF2Aciklama.Location = new Point(12, 68);
            this.lblF2Aciklama.Size = new Size(385, 40);

            this.grpFonk2.Controls.Add(this.lblF2Gun);
            this.grpFonk2.Controls.Add(this.txtF2Gun);
            this.grpFonk2.Controls.Add(this.btnF2Calistir);
            this.grpFonk2.Controls.Add(this.lblF2Aciklama);

            this.grpFonk3.Text = "3. Kritik Stok Listesi (kritikStokListele)";
            this.grpFonk3.Location = new Point(15, 144);
            this.grpFonk3.Size = new Size(412, 122);

            this.lblF3Sube.Text = "Şube No:";
            this.lblF3Sube.Location = new Point(12, 30);
            this.lblF3Sube.AutoSize = true;

            this.txtF3Sube.Location = new Point(80, 27);
            this.txtF3Sube.Size = new Size(65, 23);
            this.txtF3Sube.Text = "1";

            this.lblF3Esik.Text = "Eşik Adet:";
            this.lblF3Esik.Location = new Point(165, 30);
            this.lblF3Esik.AutoSize = true;

            this.txtF3Esik.Location = new Point(235, 27);
            this.txtF3Esik.Size = new Size(65, 23);
            this.txtF3Esik.Text = "15";

            this.btnF3Calistir.Text = "Kritik Stokları Listele";
            this.btnF3Calistir.Location = new Point(12, 68);
            this.btnF3Calistir.Size = new Size(200, 28);
            this.btnF3Calistir.Click += new EventHandler(this.btnF3Calistir_Click);

            this.grpFonk3.Controls.Add(this.lblF3Sube);
            this.grpFonk3.Controls.Add(this.txtF3Sube);
            this.grpFonk3.Controls.Add(this.lblF3Esik);
            this.grpFonk3.Controls.Add(this.txtF3Esik);
            this.grpFonk3.Controls.Add(this.btnF3Calistir);

            this.grpFonk4.Text = "4. Kategori Fiyat Güncelle (kategoriFiyatGuncelle)";
            this.grpFonk4.Location = new Point(443, 144);
            this.grpFonk4.Size = new Size(412, 122);

            this.lblF4Kat.Text = "Kategori:";
            this.lblF4Kat.Location = new Point(12, 28);
            this.lblF4Kat.AutoSize = true;

            this.cmbF4Kategori.Location = new Point(85, 25);
            this.cmbF4Kategori.Size = new Size(200, 23);
            this.cmbF4Kategori.DropDownStyle = ComboBoxStyle.DropDownList;

            this.lblF4Oran.Text = "Oran (%):";
            this.lblF4Oran.Location = new Point(12, 60);
            this.lblF4Oran.AutoSize = true;

            this.txtF4Oran.Location = new Point(85, 57);
            this.txtF4Oran.Size = new Size(80, 23);
            this.txtF4Oran.Text = "10";

            this.btnF4Calistir.Text = "Fiyatları Güncelle";
            this.btnF4Calistir.Location = new Point(185, 55);
            this.btnF4Calistir.Size = new Size(210, 28);
            this.btnF4Calistir.Click += new EventHandler(this.btnF4Calistir_Click);

            this.lblF4Not.Text = "(Örn: 10 = %10 zam, -10 = %10 indirim)";
            this.lblF4Not.Location = new Point(12, 92);
            this.lblF4Not.Size = new Size(385, 20);

            this.grpFonk4.Controls.Add(this.lblF4Kat);
            this.grpFonk4.Controls.Add(this.cmbF4Kategori);
            this.grpFonk4.Controls.Add(this.lblF4Oran);
            this.grpFonk4.Controls.Add(this.txtF4Oran);
            this.grpFonk4.Controls.Add(this.btnF4Calistir);
            this.grpFonk4.Controls.Add(this.lblF4Not);

            this.lblSonucBaslik.Text = "Fonksiyon Sonucu:";
            this.lblSonucBaslik.Location = new Point(15, 276);
            this.lblSonucBaslik.AutoSize = true;

            this.dgvFonksiyonSonuc.Location = new Point(15, 298);
            this.dgvFonksiyonSonuc.Size = new Size(840, 240);
            this.dgvFonksiyonSonuc.ReadOnly = true;
            this.dgvFonksiyonSonuc.AllowUserToAddRows = false;
            this.dgvFonksiyonSonuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFonksiyonSonuc.MultiSelect = false;
            this.dgvFonksiyonSonuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.tabFonksiyonlar.Controls.Add(this.grpFonk1);
            this.tabFonksiyonlar.Controls.Add(this.grpFonk2);
            this.tabFonksiyonlar.Controls.Add(this.grpFonk3);
            this.tabFonksiyonlar.Controls.Add(this.grpFonk4);
            this.tabFonksiyonlar.Controls.Add(this.lblSonucBaslik);
            this.tabFonksiyonlar.Controls.Add(this.dgvFonksiyonSonuc);

            this.ClientSize = new Size(900, 600);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Zincir Market Yönetim Sistemi";
            this.Load += new EventHandler(this.Form1_Load);

            this.ResumeLayout(false);
        }
    }
}

namespace KlinikPet
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelBaslik = new Panel();
            lblBaslik = new Label();
            sekmeler = new TabControl();
            tabMusteri = new TabPage();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            dgvMusteri = new DataGridView();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblTelefon = new Label();
            txtTelefon = new TextBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnHarcama = new Button();
            lblHarcama = new Label();
            tabAsi = new TabPage();
            nudHayvanId = new NumericUpDown();
            lblHayvanId = new Label();
            btnAsiGecmisi = new Button();
            dgvAsi = new DataGridView();
            tabRandevu = new TabPage();
            btnRandevuIptal = new Button();
            nudRVetId = new NumericUpDown();
            nudRHayvanId = new NumericUpDown();
            lblRHayvan = new Label();
            lblRVet = new Label();
            lblRTarih = new Label();
            dtpRandevu = new DateTimePicker();
            lblRAciklama = new Label();
            txtRAciklama = new TextBox();
            btnRandevuOlustur = new Button();
            dgvRandevu = new DataGridView();
            tabYaklasan = new TabPage();
            lblGun = new Label();
            nudGun = new NumericUpDown();
            btnYaklasan = new Button();
            dgvYaklasan = new DataGridView();
            tabSatis = new TabPage();
            lblSMusteri = new Label();
            nudSMusteriId = new NumericUpDown();
            lblSUrun = new Label();
            nudSUrunId = new NumericUpDown();
            lblSAdet = new Label();
            nudSAdet = new NumericUpDown();
            btnSat = new Button();
            dgvUrun = new DataGridView();
            dgvSatis = new DataGridView();
            tabVeteriner = new TabPage();
            lblVAra = new Label();
            txtVAra = new TextBox();
            btnVAra = new Button();
            dgvVet = new DataGridView();
            lblVAd = new Label();
            txtVAd = new TextBox();
            lblVSoyad = new Label();
            txtVSoyad = new TextBox();
            lblVTelefon = new Label();
            txtVTelefon = new TextBox();
            lblVUzmanlik = new Label();
            txtVUzmanlik = new TextBox();
            lblVMaas = new Label();
            nudVMaas = new NumericUpDown();
            lblVDiploma = new Label();
            txtVDiploma = new TextBox();
            btnVEkle = new Button();
            btnVGuncelle = new Button();
            btnVSil = new Button();
            tabAdmin = new TabPage();
            dgvAdmin = new DataGridView();
            gbStok = new GroupBox();
            lblAStokUrun = new Label();
            nudAStokUrun = new NumericUpDown();
            lblAStokAdet = new Label();
            nudAStokAdet = new NumericUpDown();
            btnStokEkle = new Button();
            gbFiyat = new GroupBox();
            lblAFiyatUrun = new Label();
            nudAFiyatUrun = new NumericUpDown();
            lblAYeniFiyat = new Label();
            nudAYeniFiyat = new NumericUpDown();
            btnFiyatDegistir = new Button();
            dgvFiyatGecmisi = new DataGridView();
            panelBaslik.SuspendLayout();
            sekmeler.SuspendLayout();
            tabMusteri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteri).BeginInit();
            tabAsi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudHayvanId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsi).BeginInit();
            tabRandevu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudRVetId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRHayvanId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRandevu).BeginInit();
            tabYaklasan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvYaklasan).BeginInit();
            tabSatis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSMusteriId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSUrunId).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSAdet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatis).BeginInit();
            tabVeteriner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVet).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudVMaas).BeginInit();
            tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAdmin).BeginInit();
            gbStok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAStokUrun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAStokAdet).BeginInit();
            gbFiyat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudAFiyatUrun).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAYeniFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFiyatGecmisi).BeginInit();
            SuspendLayout();
            // 
            // panelBaslik
            // 
            panelBaslik.BackColor = Color.FromArgb(63, 81, 181);
            panelBaslik.Controls.Add(lblBaslik);
            panelBaslik.Dock = DockStyle.Top;
            panelBaslik.Location = new Point(0, 0);
            panelBaslik.Margin = new Padding(3, 4, 3, 4);
            panelBaslik.Name = "panelBaslik";
            panelBaslik.Size = new Size(1143, 80);
            panelBaslik.TabIndex = 1;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(17, 13);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(574, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "KlinikPet - Veteriner Kliniği ve Pet Shop";
            // 
            // sekmeler
            // 
            sekmeler.Controls.Add(tabMusteri);
            sekmeler.Controls.Add(tabVeteriner);
            sekmeler.Controls.Add(tabAsi);
            sekmeler.Controls.Add(tabRandevu);
            sekmeler.Controls.Add(tabYaklasan);
            sekmeler.Controls.Add(tabSatis);
            sekmeler.Controls.Add(tabAdmin);
            sekmeler.Dock = DockStyle.Fill;
            sekmeler.Font = new Font("Segoe UI", 11F);
            sekmeler.Location = new Point(0, 80);
            sekmeler.Margin = new Padding(3, 4, 3, 4);
            sekmeler.Name = "sekmeler";
            sekmeler.SelectedIndex = 0;
            sekmeler.Size = new Size(1143, 787);
            sekmeler.TabIndex = 0;
            // 
            // tabMusteri
            // 
            tabMusteri.BackColor = Color.White;
            tabMusteri.Controls.Add(lblAra);
            tabMusteri.Controls.Add(txtAra);
            tabMusteri.Controls.Add(btnAra);
            tabMusteri.Controls.Add(dgvMusteri);
            tabMusteri.Controls.Add(lblAd);
            tabMusteri.Controls.Add(txtAd);
            tabMusteri.Controls.Add(lblSoyad);
            tabMusteri.Controls.Add(txtSoyad);
            tabMusteri.Controls.Add(lblTelefon);
            tabMusteri.Controls.Add(txtTelefon);
            tabMusteri.Controls.Add(btnEkle);
            tabMusteri.Controls.Add(btnGuncelle);
            tabMusteri.Controls.Add(btnSil);
            tabMusteri.Controls.Add(btnHarcama);
            tabMusteri.Controls.Add(lblHarcama);
            tabMusteri.Location = new Point(4, 34);
            tabMusteri.Margin = new Padding(3, 4, 3, 4);
            tabMusteri.Name = "tabMusteri";
            tabMusteri.Size = new Size(1135, 749);
            tabMusteri.TabIndex = 0;
            tabMusteri.Text = "Müşteriler";
            // 
            // lblAra
            // 
            lblAra.AutoSize = true;
            lblAra.Location = new Point(17, 29);
            lblAra.Name = "lblAra";
            lblAra.Size = new Size(45, 25);
            lblAra.TabIndex = 0;
            lblAra.Text = "Ara:";
            // 
            // txtAra
            // 
            txtAra.Location = new Point(69, 24);
            txtAra.Margin = new Padding(3, 4, 3, 4);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ad, soyad veya telefon";
            txtAra.Size = new Size(342, 32);
            txtAra.TabIndex = 1;
            // 
            // btnAra
            // 
            btnAra.BackColor = Color.FromArgb(52, 152, 219);
            btnAra.Cursor = Cursors.Hand;
            btnAra.FlatAppearance.BorderSize = 0;
            btnAra.FlatStyle = FlatStyle.Flat;
            btnAra.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAra.ForeColor = Color.White;
            btnAra.Location = new Point(429, 19);
            btnAra.Margin = new Padding(3, 4, 3, 4);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(114, 47);
            btnAra.TabIndex = 2;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = false;
            btnAra.Click += btnAra_Click;
            // 
            // dgvMusteri
            // 
            dgvMusteri.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMusteri.ColumnHeadersHeight = 29;
            dgvMusteri.Location = new Point(17, 80);
            dgvMusteri.Margin = new Padding(3, 4, 3, 4);
            dgvMusteri.Name = "dgvMusteri";
            dgvMusteri.RowHeadersWidth = 51;
            dgvMusteri.Size = new Size(1091, 400);
            dgvMusteri.TabIndex = 3;
            dgvMusteri.CellClick += dgvMusteri_CellClick;
            // 
            // lblAd
            // 
            lblAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblAd.AutoSize = true;
            lblAd.Location = new Point(17, 523);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(39, 25);
            lblAd.TabIndex = 4;
            lblAd.Text = "Ad:";
            // 
            // txtAd
            // 
            txtAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtAd.Location = new Point(74, 517);
            txtAd.Margin = new Padding(3, 4, 3, 4);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(182, 32);
            txtAd.TabIndex = 5;
            // 
            // lblSoyad
            // 
            lblSoyad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSoyad.AutoSize = true;
            lblSoyad.Location = new Point(280, 523);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(67, 25);
            lblSoyad.TabIndex = 6;
            lblSoyad.Text = "Soyad:";
            // 
            // txtSoyad
            // 
            txtSoyad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtSoyad.Location = new Point(354, 517);
            txtSoyad.Margin = new Padding(3, 4, 3, 4);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(182, 32);
            txtSoyad.TabIndex = 7;
            // 
            // lblTelefon
            // 
            lblTelefon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTelefon.AutoSize = true;
            lblTelefon.Location = new Point(560, 523);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(77, 25);
            lblTelefon.TabIndex = 8;
            lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            txtTelefon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtTelefon.Location = new Point(646, 517);
            txtTelefon.Margin = new Padding(3, 4, 3, 4);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(182, 32);
            txtTelefon.TabIndex = 9;
            // 
            // btnEkle
            // 
            btnEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnEkle.BackColor = Color.FromArgb(46, 174, 96);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(17, 587);
            btnEkle.Margin = new Padding(3, 4, 3, 4);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(126, 51);
            btnEkle.TabIndex = 10;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGuncelle.BackColor = Color.FromArgb(243, 156, 18);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(154, 587);
            btnGuncelle.Margin = new Padding(3, 4, 3, 4);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(126, 51);
            btnGuncelle.TabIndex = 11;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSil.BackColor = Color.FromArgb(231, 76, 60);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(291, 587);
            btnSil.Margin = new Padding(3, 4, 3, 4);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(126, 51);
            btnSil.TabIndex = 12;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnHarcama
            // 
            btnHarcama.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHarcama.BackColor = Color.FromArgb(142, 68, 173);
            btnHarcama.Cursor = Cursors.Hand;
            btnHarcama.FlatAppearance.BorderSize = 0;
            btnHarcama.FlatStyle = FlatStyle.Flat;
            btnHarcama.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnHarcama.ForeColor = Color.White;
            btnHarcama.Location = new Point(429, 587);
            btnHarcama.Margin = new Padding(3, 4, 3, 4);
            btnHarcama.Name = "btnHarcama";
            btnHarcama.Size = new Size(194, 51);
            btnHarcama.TabIndex = 13;
            btnHarcama.Text = "Toplam Harcama";
            btnHarcama.UseVisualStyleBackColor = false;
            btnHarcama.Click += btnHarcama_Click;
            // 
            // lblHarcama
            // 
            lblHarcama.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblHarcama.AutoSize = true;
            lblHarcama.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHarcama.ForeColor = Color.FromArgb(142, 68, 173);
            lblHarcama.Location = new Point(646, 597);
            lblHarcama.Name = "lblHarcama";
            lblHarcama.Size = new Size(187, 28);
            lblHarcama.TabIndex = 14;
            lblHarcama.Text = "Toplam harcama: -";
            // 
            // tabAsi
            // 
            tabAsi.BackColor = Color.White;
            tabAsi.Controls.Add(nudHayvanId);
            tabAsi.Controls.Add(lblHayvanId);
            tabAsi.Controls.Add(btnAsiGecmisi);
            tabAsi.Controls.Add(dgvAsi);
            tabAsi.Location = new Point(4, 34);
            tabAsi.Margin = new Padding(3, 4, 3, 4);
            tabAsi.Name = "tabAsi";
            tabAsi.Size = new Size(1135, 749);
            tabAsi.TabIndex = 1;
            tabAsi.Text = "Aşı Geçmişi";
            // 
            // nudHayvanId
            // 
            nudHayvanId.Location = new Point(124, 27);
            nudHayvanId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudHayvanId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudHayvanId.Name = "nudHayvanId";
            nudHayvanId.Size = new Size(105, 32);
            nudHayvanId.TabIndex = 4;
            nudHayvanId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblHayvanId
            // 
            lblHayvanId.AutoSize = true;
            lblHayvanId.Location = new Point(17, 29);
            lblHayvanId.Name = "lblHayvanId";
            lblHayvanId.Size = new Size(101, 25);
            lblHayvanId.TabIndex = 0;
            lblHayvanId.Text = "Hayvan ID:";
            // 
            // btnAsiGecmisi
            // 
            btnAsiGecmisi.BackColor = Color.FromArgb(46, 174, 96);
            btnAsiGecmisi.Cursor = Cursors.Hand;
            btnAsiGecmisi.FlatAppearance.BorderSize = 0;
            btnAsiGecmisi.FlatStyle = FlatStyle.Flat;
            btnAsiGecmisi.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnAsiGecmisi.ForeColor = Color.White;
            btnAsiGecmisi.Location = new Point(257, 19);
            btnAsiGecmisi.Margin = new Padding(3, 4, 3, 4);
            btnAsiGecmisi.Name = "btnAsiGecmisi";
            btnAsiGecmisi.Size = new Size(240, 47);
            btnAsiGecmisi.TabIndex = 2;
            btnAsiGecmisi.Text = "Aşı Geçmişini Getir";
            btnAsiGecmisi.UseVisualStyleBackColor = false;
            btnAsiGecmisi.Click += btnAsiGecmisi_Click;
            // 
            // dgvAsi
            // 
            dgvAsi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAsi.ColumnHeadersHeight = 29;
            dgvAsi.Location = new Point(17, 80);
            dgvAsi.Margin = new Padding(3, 4, 3, 4);
            dgvAsi.Name = "dgvAsi";
            dgvAsi.RowHeadersWidth = 51;
            dgvAsi.Size = new Size(1091, 560);
            dgvAsi.TabIndex = 3;
            // 
            // tabRandevu
            // 
            tabRandevu.BackColor = Color.White;
            tabRandevu.Controls.Add(btnRandevuIptal);
            tabRandevu.Controls.Add(nudRVetId);
            tabRandevu.Controls.Add(nudRHayvanId);
            tabRandevu.Controls.Add(lblRHayvan);
            tabRandevu.Controls.Add(lblRVet);
            tabRandevu.Controls.Add(lblRTarih);
            tabRandevu.Controls.Add(dtpRandevu);
            tabRandevu.Controls.Add(lblRAciklama);
            tabRandevu.Controls.Add(txtRAciklama);
            tabRandevu.Controls.Add(btnRandevuOlustur);
            tabRandevu.Controls.Add(dgvRandevu);
            tabRandevu.Location = new Point(4, 34);
            tabRandevu.Margin = new Padding(3, 4, 3, 4);
            tabRandevu.Name = "tabRandevu";
            tabRandevu.Size = new Size(1135, 749);
            tabRandevu.TabIndex = 2;
            tabRandevu.Text = "Randevu";
            // 
            // btnRandevuIptal
            // 
            btnRandevuIptal.BackColor = Color.Red;
            btnRandevuIptal.Cursor = Cursors.Hand;
            btnRandevuIptal.FlatAppearance.BorderSize = 0;
            btnRandevuIptal.FlatStyle = FlatStyle.Flat;
            btnRandevuIptal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRandevuIptal.ForeColor = Color.White;
            btnRandevuIptal.Location = new Point(393, 189);
            btnRandevuIptal.Margin = new Padding(3, 4, 3, 4);
            btnRandevuIptal.Name = "btnRandevuIptal";
            btnRandevuIptal.Size = new Size(115, 49);
            btnRandevuIptal.TabIndex = 12;
            btnRandevuIptal.Text = "İptal Et";
            btnRandevuIptal.UseVisualStyleBackColor = false;
            btnRandevuIptal.Click += btnRandevuIptal_Click;
            // 
            // nudRVetId
            // 
            nudRVetId.Location = new Point(429, 27);
            nudRVetId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudRVetId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRVetId.Name = "nudRVetId";
            nudRVetId.Size = new Size(113, 32);
            nudRVetId.TabIndex = 11;
            nudRVetId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudRHayvanId
            // 
            nudRHayvanId.Location = new Point(143, 27);
            nudRHayvanId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudRHayvanId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRHayvanId.Name = "nudRHayvanId";
            nudRHayvanId.Size = new Size(113, 32);
            nudRHayvanId.TabIndex = 10;
            nudRHayvanId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblRHayvan
            // 
            lblRHayvan.AutoSize = true;
            lblRHayvan.Location = new Point(17, 29);
            lblRHayvan.Name = "lblRHayvan";
            lblRHayvan.Size = new Size(101, 25);
            lblRHayvan.TabIndex = 0;
            lblRHayvan.Text = "Hayvan ID:";
            // 
            // lblRVet
            // 
            lblRVet.AutoSize = true;
            lblRVet.Location = new Point(297, 29);
            lblRVet.Name = "lblRVet";
            lblRVet.Size = new Size(116, 25);
            lblRVet.TabIndex = 2;
            lblRVet.Text = "Veteriner ID:";
            // 
            // lblRTarih
            // 
            lblRTarih.AutoSize = true;
            lblRTarih.Location = new Point(17, 83);
            lblRTarih.Name = "lblRTarih";
            lblRTarih.Size = new Size(101, 25);
            lblRTarih.TabIndex = 4;
            lblRTarih.Text = "Tarih-Saat:";
            // 
            // dtpRandevu
            // 
            dtpRandevu.CustomFormat = "yyyy-MM-dd HH:mm";
            dtpRandevu.Format = DateTimePickerFormat.Custom;
            dtpRandevu.Location = new Point(143, 77);
            dtpRandevu.Margin = new Padding(3, 4, 3, 4);
            dtpRandevu.Name = "dtpRandevu";
            dtpRandevu.Size = new Size(262, 32);
            dtpRandevu.TabIndex = 5;
            // 
            // lblRAciklama
            // 
            lblRAciklama.AutoSize = true;
            lblRAciklama.Location = new Point(17, 136);
            lblRAciklama.Name = "lblRAciklama";
            lblRAciklama.Size = new Size(92, 25);
            lblRAciklama.TabIndex = 6;
            lblRAciklama.Text = "Açıklama:";
            // 
            // txtRAciklama
            // 
            txtRAciklama.Location = new Point(143, 131);
            txtRAciklama.Margin = new Padding(3, 4, 3, 4);
            txtRAciklama.Name = "txtRAciklama";
            txtRAciklama.Size = new Size(399, 32);
            txtRAciklama.TabIndex = 7;
            // 
            // btnRandevuOlustur
            // 
            btnRandevuOlustur.BackColor = Color.FromArgb(233, 30, 99);
            btnRandevuOlustur.Cursor = Cursors.Hand;
            btnRandevuOlustur.FlatAppearance.BorderSize = 0;
            btnRandevuOlustur.FlatStyle = FlatStyle.Flat;
            btnRandevuOlustur.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRandevuOlustur.ForeColor = Color.White;
            btnRandevuOlustur.Location = new Point(143, 187);
            btnRandevuOlustur.Margin = new Padding(3, 4, 3, 4);
            btnRandevuOlustur.Name = "btnRandevuOlustur";
            btnRandevuOlustur.Size = new Size(229, 51);
            btnRandevuOlustur.TabIndex = 8;
            btnRandevuOlustur.Text = "Randevu Oluştur";
            btnRandevuOlustur.UseVisualStyleBackColor = false;
            btnRandevuOlustur.Click += btnRandevuOlustur_Click;
            // 
            // dgvRandevu
            // 
            dgvRandevu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRandevu.ColumnHeadersHeight = 29;
            dgvRandevu.Location = new Point(17, 260);
            dgvRandevu.Margin = new Padding(3, 4, 3, 4);
            dgvRandevu.Name = "dgvRandevu";
            dgvRandevu.RowHeadersWidth = 51;
            dgvRandevu.Size = new Size(1091, 380);
            dgvRandevu.TabIndex = 9;
            // 
            // tabYaklasan
            // 
            tabYaklasan.BackColor = Color.White;
            tabYaklasan.Controls.Add(lblGun);
            tabYaklasan.Controls.Add(nudGun);
            tabYaklasan.Controls.Add(btnYaklasan);
            tabYaklasan.Controls.Add(dgvYaklasan);
            tabYaklasan.Location = new Point(4, 34);
            tabYaklasan.Margin = new Padding(3, 4, 3, 4);
            tabYaklasan.Name = "tabYaklasan";
            tabYaklasan.Size = new Size(1135, 749);
            tabYaklasan.TabIndex = 3;
            tabYaklasan.Text = "Yaklaşan Aşılar";
            // 
            // lblGun
            // 
            lblGun.AutoSize = true;
            lblGun.Location = new Point(17, 29);
            lblGun.Name = "lblGun";
            lblGun.Size = new Size(140, 25);
            lblGun.TabIndex = 0;
            lblGun.Text = "Kaç gün içinde:";
            // 
            // nudGun
            // 
            nudGun.Location = new Point(171, 24);
            nudGun.Margin = new Padding(3, 4, 3, 4);
            nudGun.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            nudGun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudGun.Name = "nudGun";
            nudGun.Size = new Size(91, 32);
            nudGun.TabIndex = 1;
            nudGun.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnYaklasan
            // 
            btnYaklasan.BackColor = Color.FromArgb(243, 156, 18);
            btnYaklasan.Cursor = Cursors.Hand;
            btnYaklasan.FlatAppearance.BorderSize = 0;
            btnYaklasan.FlatStyle = FlatStyle.Flat;
            btnYaklasan.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnYaklasan.ForeColor = Color.White;
            btnYaklasan.Location = new Point(282, 16);
            btnYaklasan.Margin = new Padding(3, 4, 3, 4);
            btnYaklasan.Name = "btnYaklasan";
            btnYaklasan.Size = new Size(149, 47);
            btnYaklasan.TabIndex = 2;
            btnYaklasan.Text = "Listele";
            btnYaklasan.UseVisualStyleBackColor = false;
            btnYaklasan.Click += btnYaklasan_Click;
            // 
            // dgvYaklasan
            // 
            dgvYaklasan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvYaklasan.ColumnHeadersHeight = 29;
            dgvYaklasan.Location = new Point(17, 80);
            dgvYaklasan.Margin = new Padding(3, 4, 3, 4);
            dgvYaklasan.Name = "dgvYaklasan";
            dgvYaklasan.RowHeadersWidth = 51;
            dgvYaklasan.Size = new Size(1091, 560);
            dgvYaklasan.TabIndex = 3;
            // 
            // tabSatis
            // 
            tabSatis.BackColor = Color.White;
            tabSatis.Controls.Add(lblSMusteri);
            tabSatis.Controls.Add(nudSMusteriId);
            tabSatis.Controls.Add(lblSUrun);
            tabSatis.Controls.Add(nudSUrunId);
            tabSatis.Controls.Add(lblSAdet);
            tabSatis.Controls.Add(nudSAdet);
            tabSatis.Controls.Add(btnSat);
            tabSatis.Controls.Add(dgvUrun);
            tabSatis.Controls.Add(dgvSatis);
            tabSatis.Location = new Point(4, 34);
            tabSatis.Margin = new Padding(3, 4, 3, 4);
            tabSatis.Name = "tabSatis";
            tabSatis.Size = new Size(1135, 749);
            tabSatis.TabIndex = 4;
            tabSatis.Text = "Satış";
            // 
            // lblSMusteri
            // 
            lblSMusteri.AutoSize = true;
            lblSMusteri.Location = new Point(17, 29);
            lblSMusteri.Name = "lblSMusteri";
            lblSMusteri.Size = new Size(111, 25);
            lblSMusteri.TabIndex = 0;
            lblSMusteri.Text = "Müşteri ID:";
            // 
            // nudSMusteriId
            // 
            nudSMusteriId.Location = new Point(140, 27);
            nudSMusteriId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSMusteriId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSMusteriId.Name = "nudSMusteriId";
            nudSMusteriId.Size = new Size(100, 32);
            nudSMusteriId.TabIndex = 1;
            nudSMusteriId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSUrun
            // 
            lblSUrun.AutoSize = true;
            lblSUrun.Location = new Point(265, 29);
            lblSUrun.Name = "lblSUrun";
            lblSUrun.Size = new Size(82, 25);
            lblSUrun.TabIndex = 2;
            lblSUrun.Text = "Ürün ID:";
            // 
            // nudSUrunId
            // 
            nudSUrunId.Location = new Point(355, 27);
            nudSUrunId.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSUrunId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSUrunId.Name = "nudSUrunId";
            nudSUrunId.Size = new Size(100, 32);
            nudSUrunId.TabIndex = 3;
            nudSUrunId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSAdet
            // 
            lblSAdet.AutoSize = true;
            lblSAdet.Location = new Point(480, 29);
            lblSAdet.Name = "lblSAdet";
            lblSAdet.Size = new Size(52, 25);
            lblSAdet.TabIndex = 4;
            lblSAdet.Text = "Adet:";
            // 
            // nudSAdet
            // 
            nudSAdet.Location = new Point(540, 27);
            nudSAdet.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudSAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSAdet.Name = "nudSAdet";
            nudSAdet.Size = new Size(90, 32);
            nudSAdet.TabIndex = 5;
            nudSAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSat
            // 
            btnSat.BackColor = Color.FromArgb(46, 174, 96);
            btnSat.Cursor = Cursors.Hand;
            btnSat.FlatAppearance.BorderSize = 0;
            btnSat.FlatStyle = FlatStyle.Flat;
            btnSat.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSat.ForeColor = Color.White;
            btnSat.Location = new Point(660, 16);
            btnSat.Margin = new Padding(3, 4, 3, 4);
            btnSat.Name = "btnSat";
            btnSat.Size = new Size(210, 47);
            btnSat.TabIndex = 6;
            btnSat.Text = "Satışı Kaydet";
            btnSat.UseVisualStyleBackColor = false;
            btnSat.Click += btnSat_Click;
            // 
            // dgvUrun
            // 
            dgvUrun.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvUrun.ColumnHeadersHeight = 29;
            dgvUrun.Location = new Point(17, 80);
            dgvUrun.Margin = new Padding(3, 4, 3, 4);
            dgvUrun.Name = "dgvUrun";
            dgvUrun.RowHeadersWidth = 51;
            dgvUrun.Size = new Size(520, 560);
            dgvUrun.TabIndex = 7;
            dgvUrun.CellClick += dgvUrun_CellClick;
            // 
            // dgvSatis
            // 
            dgvSatis.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSatis.ColumnHeadersHeight = 29;
            dgvSatis.Location = new Point(557, 80);
            dgvSatis.Margin = new Padding(3, 4, 3, 4);
            dgvSatis.Name = "dgvSatis";
            dgvSatis.RowHeadersWidth = 51;
            dgvSatis.Size = new Size(551, 560);
            dgvSatis.TabIndex = 8;
            // 
            // tabVeteriner
            // 
            tabVeteriner.BackColor = Color.White;
            tabVeteriner.Controls.Add(lblVAra);
            tabVeteriner.Controls.Add(txtVAra);
            tabVeteriner.Controls.Add(btnVAra);
            tabVeteriner.Controls.Add(dgvVet);
            tabVeteriner.Controls.Add(lblVAd);
            tabVeteriner.Controls.Add(txtVAd);
            tabVeteriner.Controls.Add(lblVSoyad);
            tabVeteriner.Controls.Add(txtVSoyad);
            tabVeteriner.Controls.Add(lblVTelefon);
            tabVeteriner.Controls.Add(txtVTelefon);
            tabVeteriner.Controls.Add(lblVUzmanlik);
            tabVeteriner.Controls.Add(txtVUzmanlik);
            tabVeteriner.Controls.Add(lblVMaas);
            tabVeteriner.Controls.Add(nudVMaas);
            tabVeteriner.Controls.Add(lblVDiploma);
            tabVeteriner.Controls.Add(txtVDiploma);
            tabVeteriner.Controls.Add(btnVEkle);
            tabVeteriner.Controls.Add(btnVGuncelle);
            tabVeteriner.Controls.Add(btnVSil);
            tabVeteriner.Location = new Point(4, 34);
            tabVeteriner.Margin = new Padding(3, 4, 3, 4);
            tabVeteriner.Name = "tabVeteriner";
            tabVeteriner.Size = new Size(1135, 749);
            tabVeteriner.TabIndex = 5;
            tabVeteriner.Text = "Veterinerler";
            // 
            // lblVAra
            // 
            lblVAra.AutoSize = true;
            lblVAra.Location = new Point(17, 29);
            lblVAra.Name = "lblVAra";
            lblVAra.Size = new Size(45, 25);
            lblVAra.TabIndex = 0;
            lblVAra.Text = "Ara:";
            // 
            // txtVAra
            // 
            txtVAra.Location = new Point(69, 24);
            txtVAra.Margin = new Padding(3, 4, 3, 4);
            txtVAra.Name = "txtVAra";
            txtVAra.PlaceholderText = "Ad, soyad, telefon veya uzmanlık";
            txtVAra.Size = new Size(342, 32);
            txtVAra.TabIndex = 1;
            // 
            // btnVAra
            // 
            btnVAra.BackColor = Color.FromArgb(52, 152, 219);
            btnVAra.Cursor = Cursors.Hand;
            btnVAra.FlatAppearance.BorderSize = 0;
            btnVAra.FlatStyle = FlatStyle.Flat;
            btnVAra.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnVAra.ForeColor = Color.White;
            btnVAra.Location = new Point(429, 19);
            btnVAra.Margin = new Padding(3, 4, 3, 4);
            btnVAra.Name = "btnVAra";
            btnVAra.Size = new Size(114, 47);
            btnVAra.TabIndex = 2;
            btnVAra.Text = "Ara";
            btnVAra.UseVisualStyleBackColor = false;
            btnVAra.Click += btnVAra_Click;
            // 
            // dgvVet
            // 
            dgvVet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvVet.ColumnHeadersHeight = 29;
            dgvVet.Location = new Point(17, 80);
            dgvVet.Margin = new Padding(3, 4, 3, 4);
            dgvVet.Name = "dgvVet";
            dgvVet.RowHeadersWidth = 51;
            dgvVet.Size = new Size(1091, 400);
            dgvVet.TabIndex = 3;
            dgvVet.CellClick += dgvVet_CellClick;
            // 
            // lblVAd
            // 
            lblVAd.AutoSize = true;
            lblVAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVAd.Location = new Point(17, 506);
            lblVAd.Name = "lblVAd";
            lblVAd.Size = new Size(39, 25);
            lblVAd.TabIndex = 4;
            lblVAd.Text = "Ad:";
            // 
            // txtVAd
            // 
            txtVAd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtVAd.Location = new Point(130, 500);
            txtVAd.Margin = new Padding(3, 4, 3, 4);
            txtVAd.Name = "txtVAd";
            txtVAd.Size = new Size(170, 32);
            txtVAd.TabIndex = 5;
            // 
            // lblVSoyad
            // 
            lblVSoyad.AutoSize = true;
            lblVSoyad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVSoyad.Location = new Point(330, 506);
            lblVSoyad.Name = "lblVSoyad";
            lblVSoyad.Size = new Size(67, 25);
            lblVSoyad.TabIndex = 6;
            lblVSoyad.Text = "Soyad:";
            // 
            // txtVSoyad
            // 
            txtVSoyad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtVSoyad.Location = new Point(405, 500);
            txtVSoyad.Margin = new Padding(3, 4, 3, 4);
            txtVSoyad.Name = "txtVSoyad";
            txtVSoyad.Size = new Size(170, 32);
            txtVSoyad.TabIndex = 7;
            // 
            // lblVTelefon
            // 
            lblVTelefon.AutoSize = true;
            lblVTelefon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVTelefon.Location = new Point(605, 506);
            lblVTelefon.Name = "lblVTelefon";
            lblVTelefon.Size = new Size(77, 25);
            lblVTelefon.TabIndex = 8;
            lblVTelefon.Text = "Telefon:";
            // 
            // txtVTelefon
            // 
            txtVTelefon.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtVTelefon.Location = new Point(690, 500);
            txtVTelefon.Margin = new Padding(3, 4, 3, 4);
            txtVTelefon.Name = "txtVTelefon";
            txtVTelefon.Size = new Size(170, 32);
            txtVTelefon.TabIndex = 9;
            // 
            // lblVUzmanlik
            // 
            lblVUzmanlik.AutoSize = true;
            lblVUzmanlik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVUzmanlik.Location = new Point(17, 556);
            lblVUzmanlik.Name = "lblVUzmanlik";
            lblVUzmanlik.Size = new Size(91, 25);
            lblVUzmanlik.TabIndex = 10;
            lblVUzmanlik.Text = "Uzmanlık:";
            // 
            // txtVUzmanlik
            // 
            txtVUzmanlik.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtVUzmanlik.Location = new Point(130, 550);
            txtVUzmanlik.Margin = new Padding(3, 4, 3, 4);
            txtVUzmanlik.Name = "txtVUzmanlik";
            txtVUzmanlik.Size = new Size(170, 32);
            txtVUzmanlik.TabIndex = 11;
            // 
            // lblVMaas
            // 
            lblVMaas.AutoSize = true;
            lblVMaas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVMaas.Location = new Point(330, 556);
            lblVMaas.Name = "lblVMaas";
            lblVMaas.Size = new Size(58, 25);
            lblVMaas.TabIndex = 12;
            lblVMaas.Text = "Maaş:";
            // 
            // nudVMaas
            // 
            nudVMaas.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            nudVMaas.DecimalPlaces = 2;
            nudVMaas.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            nudVMaas.Location = new Point(405, 550);
            nudVMaas.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudVMaas.Name = "nudVMaas";
            nudVMaas.Size = new Size(170, 32);
            nudVMaas.TabIndex = 13;
            nudVMaas.ThousandsSeparator = true;
            // 
            // lblVDiploma
            // 
            lblVDiploma.AutoSize = true;
            lblVDiploma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVDiploma.Location = new Point(605, 556);
            lblVDiploma.Name = "lblVDiploma";
            lblVDiploma.Size = new Size(109, 25);
            lblVDiploma.TabIndex = 14;
            lblVDiploma.Text = "Diploma No:";
            // 
            // txtVDiploma
            // 
            txtVDiploma.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtVDiploma.Location = new Point(725, 550);
            txtVDiploma.Margin = new Padding(3, 4, 3, 4);
            txtVDiploma.Name = "txtVDiploma";
            txtVDiploma.Size = new Size(135, 32);
            txtVDiploma.TabIndex = 15;
            // 
            // btnVEkle
            // 
            btnVEkle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVEkle.BackColor = Color.FromArgb(46, 174, 96);
            btnVEkle.Cursor = Cursors.Hand;
            btnVEkle.FlatAppearance.BorderSize = 0;
            btnVEkle.FlatStyle = FlatStyle.Flat;
            btnVEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnVEkle.ForeColor = Color.White;
            btnVEkle.Location = new Point(17, 620);
            btnVEkle.Margin = new Padding(3, 4, 3, 4);
            btnVEkle.Name = "btnVEkle";
            btnVEkle.Size = new Size(126, 51);
            btnVEkle.TabIndex = 16;
            btnVEkle.Text = "Ekle";
            btnVEkle.UseVisualStyleBackColor = false;
            btnVEkle.Click += btnVEkle_Click;
            // 
            // btnVGuncelle
            // 
            btnVGuncelle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVGuncelle.BackColor = Color.FromArgb(243, 156, 18);
            btnVGuncelle.Cursor = Cursors.Hand;
            btnVGuncelle.FlatAppearance.BorderSize = 0;
            btnVGuncelle.FlatStyle = FlatStyle.Flat;
            btnVGuncelle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnVGuncelle.ForeColor = Color.White;
            btnVGuncelle.Location = new Point(154, 620);
            btnVGuncelle.Margin = new Padding(3, 4, 3, 4);
            btnVGuncelle.Name = "btnVGuncelle";
            btnVGuncelle.Size = new Size(126, 51);
            btnVGuncelle.TabIndex = 17;
            btnVGuncelle.Text = "Güncelle";
            btnVGuncelle.UseVisualStyleBackColor = false;
            btnVGuncelle.Click += btnVGuncelle_Click;
            // 
            // btnVSil
            // 
            btnVSil.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVSil.BackColor = Color.FromArgb(231, 76, 60);
            btnVSil.Cursor = Cursors.Hand;
            btnVSil.FlatAppearance.BorderSize = 0;
            btnVSil.FlatStyle = FlatStyle.Flat;
            btnVSil.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnVSil.ForeColor = Color.White;
            btnVSil.Location = new Point(291, 620);
            btnVSil.Margin = new Padding(3, 4, 3, 4);
            btnVSil.Name = "btnVSil";
            btnVSil.Size = new Size(126, 51);
            btnVSil.TabIndex = 18;
            btnVSil.Text = "Sil";
            btnVSil.UseVisualStyleBackColor = false;
            btnVSil.Click += btnVSil_Click;
            // 
            // tabAdmin
            // 
            tabAdmin.BackColor = Color.White;
            tabAdmin.Controls.Add(dgvAdmin);
            tabAdmin.Controls.Add(gbStok);
            tabAdmin.Controls.Add(gbFiyat);
            tabAdmin.Controls.Add(dgvFiyatGecmisi);
            tabAdmin.Location = new Point(4, 34);
            tabAdmin.Margin = new Padding(3, 4, 3, 4);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.Size = new Size(1135, 749);
            tabAdmin.TabIndex = 6;
            tabAdmin.Text = "Admin";
            // 
            // dgvAdmin
            // 
            dgvAdmin.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvAdmin.ColumnHeadersHeight = 29;
            dgvAdmin.Location = new Point(17, 80);
            dgvAdmin.Margin = new Padding(3, 4, 3, 4);
            dgvAdmin.Name = "dgvAdmin";
            dgvAdmin.RowHeadersWidth = 51;
            dgvAdmin.Size = new Size(600, 560);
            dgvAdmin.TabIndex = 0;
            dgvAdmin.CellClick += dgvAdmin_CellClick;
            // 
            // gbStok
            // 
            gbStok.Controls.Add(lblAStokUrun);
            gbStok.Controls.Add(nudAStokUrun);
            gbStok.Controls.Add(lblAStokAdet);
            gbStok.Controls.Add(nudAStokAdet);
            gbStok.Controls.Add(btnStokEkle);
            gbStok.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gbStok.ForeColor = Color.FromArgb(63, 81, 181);
            gbStok.Location = new Point(640, 24);
            gbStok.Margin = new Padding(3, 4, 3, 4);
            gbStok.Name = "gbStok";
            gbStok.Padding = new Padding(3, 4, 3, 4);
            gbStok.Size = new Size(468, 170);
            gbStok.TabIndex = 1;
            gbStok.TabStop = false;
            gbStok.Text = "Stok Ekle";
            // 
            // lblAStokUrun
            // 
            lblAStokUrun.AutoSize = true;
            lblAStokUrun.Font = new Font("Segoe UI", 11F);
            lblAStokUrun.Location = new Point(20, 53);
            lblAStokUrun.Name = "lblAStokUrun";
            lblAStokUrun.Size = new Size(82, 25);
            lblAStokUrun.TabIndex = 0;
            lblAStokUrun.Text = "Ürün ID:";
            // 
            // nudAStokUrun
            // 
            nudAStokUrun.Location = new Point(190, 51);
            nudAStokUrun.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudAStokUrun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAStokUrun.Name = "nudAStokUrun";
            nudAStokUrun.Size = new Size(90, 32);
            nudAStokUrun.TabIndex = 1;
            nudAStokUrun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblAStokAdet
            // 
            lblAStokAdet.AutoSize = true;
            lblAStokAdet.Font = new Font("Segoe UI", 11F);
            lblAStokAdet.Location = new Point(20, 103);
            lblAStokAdet.Name = "lblAStokAdet";
            lblAStokAdet.Size = new Size(150, 25);
            lblAStokAdet.TabIndex = 2;
            lblAStokAdet.Text = "Eklenecek adet:";
            // 
            // nudAStokAdet
            // 
            nudAStokAdet.Location = new Point(190, 101);
            nudAStokAdet.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAStokAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAStokAdet.Name = "nudAStokAdet";
            nudAStokAdet.Size = new Size(90, 32);
            nudAStokAdet.TabIndex = 3;
            nudAStokAdet.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnStokEkle
            // 
            btnStokEkle.BackColor = Color.FromArgb(46, 174, 96);
            btnStokEkle.Cursor = Cursors.Hand;
            btnStokEkle.FlatAppearance.BorderSize = 0;
            btnStokEkle.FlatStyle = FlatStyle.Flat;
            btnStokEkle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnStokEkle.ForeColor = Color.White;
            btnStokEkle.Location = new Point(305, 62);
            btnStokEkle.Margin = new Padding(3, 4, 3, 4);
            btnStokEkle.Name = "btnStokEkle";
            btnStokEkle.Size = new Size(145, 56);
            btnStokEkle.TabIndex = 4;
            btnStokEkle.Text = "Stok Ekle";
            btnStokEkle.UseVisualStyleBackColor = false;
            btnStokEkle.Click += btnStokEkle_Click;
            // 
            // gbFiyat
            // 
            gbFiyat.Controls.Add(lblAFiyatUrun);
            gbFiyat.Controls.Add(nudAFiyatUrun);
            gbFiyat.Controls.Add(lblAYeniFiyat);
            gbFiyat.Controls.Add(nudAYeniFiyat);
            gbFiyat.Controls.Add(btnFiyatDegistir);
            gbFiyat.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            gbFiyat.ForeColor = Color.FromArgb(63, 81, 181);
            gbFiyat.Location = new Point(640, 214);
            gbFiyat.Margin = new Padding(3, 4, 3, 4);
            gbFiyat.Name = "gbFiyat";
            gbFiyat.Padding = new Padding(3, 4, 3, 4);
            gbFiyat.Size = new Size(468, 170);
            gbFiyat.TabIndex = 2;
            gbFiyat.TabStop = false;
            gbFiyat.Text = "Fiyat Değiştir";
            // 
            // lblAFiyatUrun
            // 
            lblAFiyatUrun.AutoSize = true;
            lblAFiyatUrun.Font = new Font("Segoe UI", 11F);
            lblAFiyatUrun.Location = new Point(20, 53);
            lblAFiyatUrun.Name = "lblAFiyatUrun";
            lblAFiyatUrun.Size = new Size(82, 25);
            lblAFiyatUrun.TabIndex = 0;
            lblAFiyatUrun.Text = "Ürün ID:";
            // 
            // nudAFiyatUrun
            // 
            nudAFiyatUrun.Location = new Point(190, 51);
            nudAFiyatUrun.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudAFiyatUrun.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAFiyatUrun.Name = "nudAFiyatUrun";
            nudAFiyatUrun.Size = new Size(90, 32);
            nudAFiyatUrun.TabIndex = 1;
            nudAFiyatUrun.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblAYeniFiyat
            // 
            lblAYeniFiyat.AutoSize = true;
            lblAYeniFiyat.Font = new Font("Segoe UI", 11F);
            lblAYeniFiyat.Location = new Point(20, 103);
            lblAYeniFiyat.Name = "lblAYeniFiyat";
            lblAYeniFiyat.Size = new Size(100, 25);
            lblAYeniFiyat.TabIndex = 2;
            lblAYeniFiyat.Text = "Yeni fiyat:";
            // 
            // nudAYeniFiyat
            // 
            nudAYeniFiyat.DecimalPlaces = 2;
            nudAYeniFiyat.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudAYeniFiyat.Location = new Point(190, 101);
            nudAYeniFiyat.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudAYeniFiyat.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            nudAYeniFiyat.Name = "nudAYeniFiyat";
            nudAYeniFiyat.Size = new Size(105, 32);
            nudAYeniFiyat.TabIndex = 3;
            nudAYeniFiyat.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnFiyatDegistir
            // 
            btnFiyatDegistir.BackColor = Color.FromArgb(243, 156, 18);
            btnFiyatDegistir.Cursor = Cursors.Hand;
            btnFiyatDegistir.FlatAppearance.BorderSize = 0;
            btnFiyatDegistir.FlatStyle = FlatStyle.Flat;
            btnFiyatDegistir.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnFiyatDegistir.ForeColor = Color.White;
            btnFiyatDegistir.Location = new Point(310, 62);
            btnFiyatDegistir.Margin = new Padding(3, 4, 3, 4);
            btnFiyatDegistir.Name = "btnFiyatDegistir";
            btnFiyatDegistir.Size = new Size(140, 56);
            btnFiyatDegistir.TabIndex = 4;
            btnFiyatDegistir.Text = "Fiyatı Değiştir";
            btnFiyatDegistir.UseVisualStyleBackColor = false;
            btnFiyatDegistir.Click += btnFiyatDegistir_Click;
            // 
            // dgvFiyatGecmisi
            // 
            dgvFiyatGecmisi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvFiyatGecmisi.ColumnHeadersHeight = 29;
            dgvFiyatGecmisi.Location = new Point(640, 404);
            dgvFiyatGecmisi.Margin = new Padding(3, 4, 3, 4);
            dgvFiyatGecmisi.Name = "dgvFiyatGecmisi";
            dgvFiyatGecmisi.RowHeadersWidth = 51;
            dgvFiyatGecmisi.Size = new Size(468, 236);
            dgvFiyatGecmisi.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 867);
            Controls.Add(sekmeler);
            Controls.Add(panelBaslik);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1026, 784);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Klinik ve Pet Shop";
            panelBaslik.ResumeLayout(false);
            panelBaslik.PerformLayout();
            sekmeler.ResumeLayout(false);
            tabMusteri.ResumeLayout(false);
            tabMusteri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteri).EndInit();
            tabAsi.ResumeLayout(false);
            tabAsi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudHayvanId).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAsi).EndInit();
            tabRandevu.ResumeLayout(false);
            tabRandevu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudRVetId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRHayvanId).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRandevu).EndInit();
            tabYaklasan.ResumeLayout(false);
            tabYaklasan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGun).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvYaklasan).EndInit();
            tabSatis.ResumeLayout(false);
            tabSatis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSMusteriId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSUrunId).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSAdet).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvUrun).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSatis).EndInit();
            tabVeteriner.ResumeLayout(false);
            tabVeteriner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVet).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudVMaas).EndInit();
            tabAdmin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAdmin).EndInit();
            gbStok.ResumeLayout(false);
            gbStok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAStokUrun).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAStokAdet).EndInit();
            gbFiyat.ResumeLayout(false);
            gbFiyat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudAFiyatUrun).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAYeniFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFiyatGecmisi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelBaslik;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TabControl sekmeler;
        private System.Windows.Forms.TabPage tabMusteri;
        private System.Windows.Forms.TabPage tabAsi;
        private System.Windows.Forms.TabPage tabRandevu;
        private System.Windows.Forms.TabPage tabYaklasan;

        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtAra;
        private System.Windows.Forms.Button btnAra;
        private System.Windows.Forms.DataGridView dgvMusteri;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private System.Windows.Forms.TextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnHarcama;
        private System.Windows.Forms.Label lblHarcama;

        private System.Windows.Forms.Label lblHayvanId;
        private System.Windows.Forms.Button btnAsiGecmisi;
        private System.Windows.Forms.DataGridView dgvAsi;

        private System.Windows.Forms.Label lblRHayvan;
        private System.Windows.Forms.Label lblRVet;
        private System.Windows.Forms.TextBox txtRVetId;
        private System.Windows.Forms.Label lblRTarih;
        private System.Windows.Forms.DateTimePicker dtpRandevu;
        private System.Windows.Forms.Label lblRAciklama;
        private System.Windows.Forms.TextBox txtRAciklama;
        private System.Windows.Forms.Button btnRandevuOlustur;
        private System.Windows.Forms.DataGridView dgvRandevu;

        private System.Windows.Forms.Label lblGun;
        private System.Windows.Forms.NumericUpDown nudGun;
        private System.Windows.Forms.Button btnYaklasan;
        private System.Windows.Forms.DataGridView dgvYaklasan;
        private NumericUpDown nudHayvanId;
        private NumericUpDown nudRHayvanId;
        private NumericUpDown nudRVetId;
        private Button btnRandevuIptal;

        private System.Windows.Forms.TabPage tabSatis;
        private System.Windows.Forms.Label lblSMusteri;
        private NumericUpDown nudSMusteriId;
        private System.Windows.Forms.Label lblSUrun;
        private NumericUpDown nudSUrunId;
        private System.Windows.Forms.Label lblSAdet;
        private NumericUpDown nudSAdet;
        private System.Windows.Forms.Button btnSat;
        private System.Windows.Forms.DataGridView dgvUrun;
        private System.Windows.Forms.DataGridView dgvSatis;

        private System.Windows.Forms.TabPage tabVeteriner;
        private System.Windows.Forms.Label lblVAra;
        private System.Windows.Forms.TextBox txtVAra;
        private System.Windows.Forms.Button btnVAra;
        private System.Windows.Forms.DataGridView dgvVet;
        private System.Windows.Forms.Label lblVAd;
        private System.Windows.Forms.TextBox txtVAd;
        private System.Windows.Forms.Label lblVSoyad;
        private System.Windows.Forms.TextBox txtVSoyad;
        private System.Windows.Forms.Label lblVTelefon;
        private System.Windows.Forms.TextBox txtVTelefon;
        private System.Windows.Forms.Label lblVUzmanlik;
        private System.Windows.Forms.TextBox txtVUzmanlik;
        private System.Windows.Forms.Label lblVMaas;
        private NumericUpDown nudVMaas;
        private System.Windows.Forms.Label lblVDiploma;
        private System.Windows.Forms.TextBox txtVDiploma;
        private System.Windows.Forms.Button btnVEkle;
        private System.Windows.Forms.Button btnVGuncelle;
        private System.Windows.Forms.Button btnVSil;

        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.DataGridView dgvAdmin;
        private System.Windows.Forms.GroupBox gbStok;
        private System.Windows.Forms.Label lblAStokUrun;
        private NumericUpDown nudAStokUrun;
        private System.Windows.Forms.Label lblAStokAdet;
        private NumericUpDown nudAStokAdet;
        private System.Windows.Forms.Button btnStokEkle;
        private System.Windows.Forms.GroupBox gbFiyat;
        private System.Windows.Forms.Label lblAFiyatUrun;
        private NumericUpDown nudAFiyatUrun;
        private System.Windows.Forms.Label lblAYeniFiyat;
        private NumericUpDown nudAYeniFiyat;
        private System.Windows.Forms.Button btnFiyatDegistir;
        private System.Windows.Forms.DataGridView dgvFiyatGecmisi;
    }
}
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Npgsql;

namespace KlinikPet
{
    public partial class Form1 : Form
    {
        const string BaglantiMetni = "Host=localhost;Port=5432;Database=KlinikPetShopDB;Username=postgres;Password=S1u2a3t4.";
        int seciliMusteriId = 0;

        public Form1()
        {
            InitializeComponent();

            // Tablolari renkli yap
            TabloStiliUygula(dgvMusteri);
            TabloStiliUygula(dgvAsi);
            TabloStiliUygula(dgvRandevu);
            TabloStiliUygula(dgvYaklasan);
            TabloStiliUygula(dgvUrun);
            TabloStiliUygula(dgvSatis);
            TabloStiliUygula(dgvVet);
            TabloStiliUygula(dgvAdmin);
            TabloStiliUygula(dgvFiyatGecmisi);
            RandevulariYukle();
            UrunleriYukle();
            SatislariYukle();
            btnVAra_Click(null, EventArgs.Empty);
            AdminYukle();
        }

        // ---------- ARA DUGMESI ----------
        private void btnAra_Click(object sender, EventArgs e)
        {
            try
            {
                using (var baglanti = new NpgsqlConnection(BaglantiMetni))
                {
                    baglanti.Open();

                    string sql = "SELECT k.kisi_id AS \"ID\", k.ad AS \"Ad\", k.soyad AS \"Soyad\", k.telefon AS \"Telefon\" " +
                                 "FROM kisi k JOIN musteri m ON m.kisi_id = k.kisi_id " +
                                 "WHERE k.ad ILIKE @arama OR k.soyad ILIKE @arama OR k.telefon ILIKE @arama " +
                                 "ORDER BY k.kisi_id";

                    using (var komut = new NpgsqlCommand(sql, baglanti))
                    {
                        komut.Parameters.AddWithValue("arama", "%" + txtAra.Text + "%");

                        var tablo = new DataTable();
                        new NpgsqlDataAdapter(komut).Fill(tablo);
                        dgvMusteri.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Tablolarin gorunumunu guzellestirir (renkli baslik, zebra satirlar)
        void TabloStiliUygula(DataGridView g)
        {
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.BackgroundColor = Color.White;
            g.RowHeadersVisible = false;
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 38;
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(63, 81, 181);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(63, 81, 181);
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(197, 202, 233);
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 246, 252);
        }

        private void dgvMusteri_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvMusteri.Rows[e.RowIndex];
            seciliMusteriId = Convert.ToInt32(satir.Cells["ID"].Value);
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
        }
        //Butonlar kendiliginden temizlensin diye
        void KutulariTemizle()
        {
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            seciliMusteriId = 0;
        }
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" || txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Ad, soyad ve telefon boş olamaz.");
                return;
            }
            try
            {
                using (var baglanti = new NpgsqlConnection(BaglantiMetni))
                {
                    baglanti.Open();
                    using (var islem = baglanti.BeginTransaction())
                    {
                        int yeniId;

                        string sql1 = "INSERT INTO kisi (ad, soyad, telefon, kisi_rolu) " +
                                      "VALUES (@ad, @soyad, @tel, 'musteri') RETURNING kisi_id";
                        using (var komut1 = new NpgsqlCommand(sql1, baglanti, islem))
                        {
                            komut1.Parameters.AddWithValue("ad", txtAd.Text.Trim());
                            komut1.Parameters.AddWithValue("soyad", txtSoyad.Text.Trim());
                            komut1.Parameters.AddWithValue("tel", txtTelefon.Text.Trim());
                            yeniId = Convert.ToInt32(komut1.ExecuteScalar());
                        }
                        string sql2 = "INSERT INTO musteri (kisi_id, kayit_tarihi) VALUES (@id, CURRENT_DATE)";
                        using (var komut2 = new NpgsqlCommand(sql2, baglanti, islem))
                        {
                            komut2.Parameters.AddWithValue("id", yeniId);
                            komut2.ExecuteNonQuery();
                        }

                        islem.Commit();
                    }
                }

                MessageBox.Show("Müşteri eklendi.");

                //silenleri cagirdik
                KutulariTemizle();
                btnAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu telefon numarası zaten kayıtlı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Önce tablodan bir müşteri seçin.");
                return;
            }

            var cevap = MessageBox.Show("Silmek Istediginizden emin misiniz?", "Silme onayı",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;
            try
            {
                using (var baglanti = new NpgsqlConnection(BaglantiMetni))
                {
                    baglanti.Open();
                    using (var komut = new NpgsqlCommand("DELETE FROM kisi WHERE kisi_id = @id", baglanti))
                    {
                        komut.Parameters.AddWithValue("id", seciliMusteriId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Müşteri silindi.");
                KutulariTemizle();
                btnAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Bu müşterinin hayvanı veya satışı var, silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Önce tablodan bir müşteri seçin.");
                return;
            }
            if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" || txtTelefon.Text.Trim() == "")
            {
                MessageBox.Show("Ad, soyad ve telefon boş olamaz.");
                return;

            }
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "UPDATE kisi SET ad = @ad, soyad = @soyad, telefon = @tel WHERE kisi_id = @id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                        cmd.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                        cmd.Parameters.AddWithValue("@tel", txtTelefon.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", seciliMusteriId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Müşteri güncellendi.");
                KutulariTemizle();
                btnAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu telefon numarası başka bir kişide kayıtlı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnHarcama_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Önce tablodan bir müşteri seçin.");
                return;
            }
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "SELECT musteri_toplam_harcama(@id)";  //fonksiyonu sqlden cagiriyoruz
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", seciliMusteriId);
                        object sonuc = cmd.ExecuteScalar();
                        decimal toplam = (sonuc == null || sonuc == DBNull.Value) ? 0 : Convert.ToDecimal(sonuc);
                        lblHarcama.Text = "Toplam harcama: " + toplam.ToString("N2") + " TL";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnAsiGecmisi_Click(object sender, EventArgs e)
        {
            int hayvanId = (int)nudHayvanId.Value;
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "SELECT * FROM hayvan_asi_gecmisi(@id)";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", hayvanId);
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvAsi.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnRandevuOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "SELECT randevu_olustur(@h, @v, @t, @a)";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@h", (int)nudRHayvanId.Value);
                        cmd.Parameters.AddWithValue("@v", (int)nudRVetId.Value);
                        cmd.Parameters.AddWithValue("@t", dtpRandevu.Value);
                        cmd.Parameters.AddWithValue("@a", txtRAciklama.Text.Trim());
                        int yeniId = Convert.ToInt32(cmd.ExecuteScalar());
                        MessageBox.Show("Randevu oluşturuldu. No: " + yeniId);
                        RandevulariYukle();
                    }
                }
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
        void RandevulariYukle()
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = @"SELECT r.randevu_id AS ""No"", h.ad AS ""Hayvan"",
                                  k.ad || ' ' || k.soyad AS ""Veteriner"",
                                  r.randevu_tarihi AS ""Tarih"", r.durum AS ""Durum"",
                                  r.aciklama AS ""Açıklama""
                           FROM randevu r
                           JOIN hayvan h ON h.hayvan_id = r.hayvan_id
                           JOIN kisi k ON k.kisi_id = r.veteriner_id
                           ORDER BY r.randevu_tarihi";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvRandevu.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnYaklasan_Click(object sender, EventArgs e)
        {
            int gun = (int)nudGun.Value;

            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "SELECT * FROM yaklasan_asi_listesi(@gun)";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@gun", gun);
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvYaklasan.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnRandevuIptal_Click(object sender, EventArgs e)
        {
            if (dgvRandevu.CurrentRow == null)
            {
                MessageBox.Show("Önce tablodan bir randevu seçin.");
                return;
            }
            int randevuId = Convert.ToInt32(dgvRandevu.CurrentRow.Cells["No"].Value);

            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "UPDATE randevu SET durum = 'Iptal' WHERE randevu_id = @id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", randevuId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Randevu iptal edildi.");
                RandevulariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ---------- SATIS SEKMESI ----------
        void UrunleriYukle()
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = @"SELECT urun_id AS ""ID"", urun_adi AS ""Ürün"",
                                          birim_fiyat AS ""Fiyat"", stok_miktari AS ""Stok""
                                   FROM urun
                                   ORDER BY urun_id";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvUrun.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        void SatislariYukle()
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = @"SELECT s.satis_id AS ""No"", k.ad || ' ' || k.soyad AS ""Müşteri"",
                                          s.satis_tarihi AS ""Tarih"", s.toplam_tutar AS ""Toplam (TL)""
                                   FROM satis s
                                   JOIN kisi k ON k.kisi_id = s.musteri_id
                                   ORDER BY s.satis_id DESC";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvSatis.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvUrun_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            nudSUrunId.Value = Convert.ToInt32(dgvUrun.Rows[e.RowIndex].Cells["ID"].Value);
        }

        private void btnSat_Click(object sender, EventArgs e)
        {
            try
            {
                int satisId;
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    using (var islem = conn.BeginTransaction())
                    {
                        // 1) Satis basligini ekle (tarih ve toplam otomatik dolar)
                        string sql1 = "INSERT INTO satis (musteri_id) VALUES (@m) RETURNING satis_id";
                        using (var komut1 = new NpgsqlCommand(sql1, conn, islem))
                        {
                            komut1.Parameters.AddWithValue("m", (int)nudSMusteriId.Value);
                            satisId = Convert.ToInt32(komut1.ExecuteScalar());
                        }

                        // 2) Satis detayini ekle (fiyat urun tablosundan gelir).
                        //    Burada stok_dus ve satis_toplam_guncelle trigger'lari kendiliginden calisir.
                        string sql2 = "INSERT INTO satis_detayi (satis_id, urun_id, adet, birim_fiyat) " +
                                      "SELECT @s, urun_id, @a, birim_fiyat FROM urun WHERE urun_id = @u";
                        using (var komut2 = new NpgsqlCommand(sql2, conn, islem))
                        {
                            komut2.Parameters.AddWithValue("s", satisId);
                            komut2.Parameters.AddWithValue("a", (decimal)nudSAdet.Value);
                            komut2.Parameters.AddWithValue("u", (int)nudSUrunId.Value);
                            int eklenen = komut2.ExecuteNonQuery();
                            if (eklenen == 0)
                            {
                                islem.Rollback();
                                MessageBox.Show("Bu ID'ye sahip bir ürün yok.");
                                return;
                            }
                        }

                        islem.Commit();
                    }
                }

                MessageBox.Show("Satış kaydedildi. Satış No: " + satisId);
                UrunleriYukle();
                SatislariYukle();
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Bu ID'ye sahip bir müşteri yok.");
            }
            catch (PostgresException ex)
            {
                MessageBox.Show(ex.MessageText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ---------- VETERINER SEKMESI ----------
        int seciliVetId = 0;

        private void btnVAra_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = @"SELECT k.kisi_id AS ""ID"", k.ad AS ""Ad"", k.soyad AS ""Soyad"",
                                          k.telefon AS ""Telefon"", v.uzmanlik_alani AS ""Uzmanlık"",
                                          v.maas AS ""Maaş"", v.diploma_no AS ""Diploma No""
                                   FROM kisi k
                                   JOIN veteriner v ON v.kisi_id = k.kisi_id
                                   WHERE k.ad ILIKE @arama OR k.soyad ILIKE @arama
                                      OR k.telefon ILIKE @arama OR v.uzmanlik_alani ILIKE @arama
                                   ORDER BY k.kisi_id";
                    using (var da = new NpgsqlDataAdapter(sql, conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("arama", "%" + txtVAra.Text + "%");
                        DataTable tablo = new DataTable();
                        da.Fill(tablo);
                        dgvVet.DataSource = tablo;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void dgvVet_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvVet.Rows[e.RowIndex];
            seciliVetId = Convert.ToInt32(satir.Cells["ID"].Value);
            txtVAd.Text = satir.Cells["Ad"].Value.ToString();
            txtVSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtVTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtVUzmanlik.Text = satir.Cells["Uzmanlık"].Value.ToString();
            nudVMaas.Value = Convert.ToDecimal(satir.Cells["Maaş"].Value);
            txtVDiploma.Text = satir.Cells["Diploma No"].Value.ToString();
        }

        void VetKutulariTemizle()
        {
            txtVAd.Clear();
            txtVSoyad.Clear();
            txtVTelefon.Clear();
            txtVUzmanlik.Clear();
            txtVDiploma.Clear();
            nudVMaas.Value = 0;
            seciliVetId = 0;
        }

        bool VetKutulariBosMu()
        {
            return txtVAd.Text.Trim() == "" || txtVSoyad.Text.Trim() == "" ||
                   txtVTelefon.Text.Trim() == "" || txtVUzmanlik.Text.Trim() == "" ||
                   txtVDiploma.Text.Trim() == "";
        }

        private void btnVEkle_Click(object sender, EventArgs e)
        {
            if (VetKutulariBosMu())
            {
                MessageBox.Show("Ad, soyad, telefon, uzmanlık ve diploma no boş olamaz.");
                return;
            }
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    using (var islem = conn.BeginTransaction())
                    {
                        int yeniId;

                        // 1) Once ust tabloya (kisi) 'veteriner' rolu ile ekle
                        string sql1 = "INSERT INTO kisi (ad, soyad, telefon, kisi_rolu) " +
                                      "VALUES (@ad, @soyad, @tel, 'veteriner') RETURNING kisi_id";
                        using (var komut1 = new NpgsqlCommand(sql1, conn, islem))
                        {
                            komut1.Parameters.AddWithValue("ad", txtVAd.Text.Trim());
                            komut1.Parameters.AddWithValue("soyad", txtVSoyad.Text.Trim());
                            komut1.Parameters.AddWithValue("tel", txtVTelefon.Text.Trim());
                            yeniId = Convert.ToInt32(komut1.ExecuteScalar());
                        }

                        // 2) Sonra alt tabloya (veteriner) ekle. rol_kontrol trigger'i burada calisir.
                        string sql2 = "INSERT INTO veteriner (kisi_id, uzmanlik_alani, maas, diploma_no) " +
                                      "VALUES (@id, @uzm, @maas, @dip)";
                        using (var komut2 = new NpgsqlCommand(sql2, conn, islem))
                        {
                            komut2.Parameters.AddWithValue("id", yeniId);
                            komut2.Parameters.AddWithValue("uzm", txtVUzmanlik.Text.Trim());
                            komut2.Parameters.AddWithValue("maas", nudVMaas.Value);
                            komut2.Parameters.AddWithValue("dip", txtVDiploma.Text.Trim());
                            komut2.ExecuteNonQuery();
                        }

                        islem.Commit();
                    }
                }

                MessageBox.Show("Veteriner eklendi.");
                VetKutulariTemizle();
                btnVAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu telefon veya diploma numarası zaten kayıtlı.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnVGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliVetId == 0)
            {
                MessageBox.Show("Önce tablodan bir veteriner seçin.");
                return;
            }
            if (VetKutulariBosMu())
            {
                MessageBox.Show("Ad, soyad, telefon, uzmanlık ve diploma no boş olamaz.");
                return;
            }
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    using (var islem = conn.BeginTransaction())
                    {
                        string sql1 = "UPDATE kisi SET ad = @ad, soyad = @soyad, telefon = @tel WHERE kisi_id = @id";
                        using (var komut1 = new NpgsqlCommand(sql1, conn, islem))
                        {
                            komut1.Parameters.AddWithValue("ad", txtVAd.Text.Trim());
                            komut1.Parameters.AddWithValue("soyad", txtVSoyad.Text.Trim());
                            komut1.Parameters.AddWithValue("tel", txtVTelefon.Text.Trim());
                            komut1.Parameters.AddWithValue("id", seciliVetId);
                            komut1.ExecuteNonQuery();
                        }

                        string sql2 = "UPDATE veteriner SET uzmanlik_alani = @uzm, maas = @maas, diploma_no = @dip WHERE kisi_id = @id";
                        using (var komut2 = new NpgsqlCommand(sql2, conn, islem))
                        {
                            komut2.Parameters.AddWithValue("uzm", txtVUzmanlik.Text.Trim());
                            komut2.Parameters.AddWithValue("maas", nudVMaas.Value);
                            komut2.Parameters.AddWithValue("dip", txtVDiploma.Text.Trim());
                            komut2.Parameters.AddWithValue("id", seciliVetId);
                            komut2.ExecuteNonQuery();
                        }

                        islem.Commit();
                    }
                }

                MessageBox.Show("Veteriner güncellendi.");
                VetKutulariTemizle();
                btnVAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                MessageBox.Show("Bu telefon veya diploma numarası başka bir kayıtta var.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnVSil_Click(object sender, EventArgs e)
        {
            if (seciliVetId == 0)
            {
                MessageBox.Show("Önce tablodan bir veteriner seçin.");
                return;
            }

            var cevap = MessageBox.Show("Seçili veteriner silinsin mi?", "Silme onayı",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (cevap != DialogResult.Yes) return;

            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    // kisi silinince veteriner satiri CASCADE ile kendiliginden silinir
                    using (var komut = new NpgsqlCommand("DELETE FROM kisi WHERE kisi_id = @id", conn))
                    {
                        komut.Parameters.AddWithValue("id", seciliVetId);
                        komut.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Veteriner silindi.");
                VetKutulariTemizle();
                btnVAra_Click(null, EventArgs.Empty);
            }
            catch (PostgresException ex) when (ex.SqlState == "23503")
            {
                MessageBox.Show("Bu veterinerin randevusu, muayenesi veya aşı kaydı var, silinemez.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // ---------- ADMIN SEKMESI ----------
        void AdminYukle()
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();

                    string sql1 = @"SELECT urun_id AS ""ID"", urun_adi AS ""Ürün"",
                                           birim_fiyat AS ""Fiyat"", stok_miktari AS ""Stok""
                                    FROM urun
                                    ORDER BY urun_id";
                    using (var da1 = new NpgsqlDataAdapter(sql1, conn))
                    {
                        DataTable tablo1 = new DataTable();
                        da1.Fill(tablo1);
                        dgvAdmin.DataSource = tablo1;
                    }

                    string sql2 = @"SELECT f.fiyatgecmis_id AS ""No"", u.urun_adi AS ""Ürün"",
                                           f.eski_fiyat AS ""Eski"", f.yeni_fiyat AS ""Yeni"",
                                           f.degisim_tarihi AS ""Tarih""
                                    FROM fiyat_gecmisi f
                                    JOIN urun u ON u.urun_id = f.urun_id
                                    ORDER BY f.fiyatgecmis_id DESC";
                    using (var da2 = new NpgsqlDataAdapter(sql2, conn))
                    {
                        DataTable tablo2 = new DataTable();
                        da2.Fill(tablo2);
                        dgvFiyatGecmisi.DataSource = tablo2;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // Tabloda urune tiklayinca ID ve fiyat kutulari kendiliginden dolar
        private void dgvAdmin_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var satir = dgvAdmin.Rows[e.RowIndex];
            int id = Convert.ToInt32(satir.Cells["ID"].Value);
            nudAStokUrun.Value = id;
            nudAFiyatUrun.Value = id;
            nudAYeniFiyat.Value = Convert.ToDecimal(satir.Cells["Fiyat"].Value);
        }

        private void btnStokEkle_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    string sql = "UPDATE urun SET stok_miktari = stok_miktari + @adet WHERE urun_id = @id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@adet", nudAStokAdet.Value);
                        cmd.Parameters.AddWithValue("@id", (int)nudAStokUrun.Value);
                        int etkilenen = cmd.ExecuteNonQuery();
                        if (etkilenen == 0)
                        {
                            MessageBox.Show("Bu ID'ye sahip bir ürün yok.");
                            return;
                        }
                    }
                }
                MessageBox.Show("Stok eklendi.");
                AdminYukle();
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void btnFiyatDegistir_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conn = new NpgsqlConnection(BaglantiMetni))
                {
                    conn.Open();
                    // Fiyat degisince fiyat_gecmisi_kaydet trigger'i eski ve yeni fiyati kendisi kaydeder
                    string sql = "UPDATE urun SET birim_fiyat = @fiyat WHERE urun_id = @id";
                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fiyat", nudAYeniFiyat.Value);
                        cmd.Parameters.AddWithValue("@id", (int)nudAFiyatUrun.Value);
                        int etkilenen = cmd.ExecuteNonQuery();
                        if (etkilenen == 0)
                        {
                            MessageBox.Show("Bu ID'ye sahip bir ürün yok.");
                            return;
                        }
                    }
                }
                MessageBox.Show("Fiyat değiştirildi.");
                AdminYukle();
                UrunleriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
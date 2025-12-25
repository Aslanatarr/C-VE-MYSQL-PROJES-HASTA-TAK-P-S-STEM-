using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hasta_Takip_sistemi
{
    public partial class Ane_Menü : Form
    {
        private string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
        public Ane_Menü()
        {
            InitializeComponent();
            FormunTasarımı();
        }
        private void FormunTasarımı()
        {
            this.StartPosition = FormStartPosition.CenterScreen;


        }

        private void VeriYükle1()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM HastaRapor";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // DataGridView'e verileri bağla
                        guna2DataGridView1.DataSource = dt;

                        // Sütun başlıklarını Türkçeleştir
                        if (guna2DataGridView1.Columns.Count > 0)
                        {
                            guna2DataGridView1.Columns["ID"].HeaderText = "Rapor ID";
                            guna2DataGridView1.Columns["Ad"].HeaderText = "Adı";
                            guna2DataGridView1.Columns["Soyad"].HeaderText = "Soyadı";
                            guna2DataGridView1.Columns["DogumTarihi"].HeaderText = "Doğum Tarihi";
                            guna2DataGridView1.Columns["RaporTarihi"].HeaderText = "Rapor Tarihi";
                            guna2DataGridView1.Columns["RaporIcerigi"].HeaderText = "Rapor İçeriği";
                            guna2DataGridView1.Columns["DoktorAdi"].HeaderText = "Doktor Adı";
                            guna2DataGridView1.Columns["Tani"].HeaderText = "Tanı";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show(
                    "Veriler yüklenirken hata oluştu: " + ex.Message + "\nYeniden denemek ister misiniz?",
                    "Hata",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    VeriYükle1(); // Yeniden dene
                }
                else
                {
                    MessageBox.Show("Veriler yüklenemedi. Uygulama devam edecek.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void VeriYükle2()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM sifregiris";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        // DataGridView'e verileri bağla
                        guna2DataGridView2.DataSource = dt;

                        // Sütun başlıklarını Türkçeleştir
                        if (guna2DataGridView2.Columns.Count > 0)
                        {
                            guna2DataGridView2.Columns["ID"].HeaderText = "Hesap ID";
                            guna2DataGridView2.Columns["Ad"].HeaderText = "Adı";
                            guna2DataGridView2.Columns["Sifre"].HeaderText = "Sifre";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show(
                    "Veriler yüklenirken hata oluştu: " + ex.Message + "\nYeniden denemek ister misiniz?",
                    "Hata",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    VeriYükle2(); // Yeniden dene
                }
                else
                {
                    MessageBox.Show("Veriler yüklenemedi. Uygulama devam edecek.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Ane_Menü_Load(object sender, EventArgs e)
        {
            VeriYükle1();
            VeriYükle2();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string ad = guna2TextBox1.Text.Trim();
            string soyad = guna2TextBox2.Text.Trim();
            string dogumTarihi = guna2DateTimePicker1.Text.Trim();
            string raporTarihi = guna2DateTimePicker2.Text.Trim();
            string raporIcerigi = guna2TextBox5.Text.Trim();
            string doktorAdi = guna2ComboBox1.Text.Trim();
            string tani = guna2ComboBox2.Text.Trim();

            // Zorunlu alan kontrolü
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(raporTarihi))
            {
                MessageBox.Show("Ad, Soyad ve Rapor Tarihi alanları zorunludur!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Tarih formatı kontrolü
            DateTime parsedDogumTarihi;
            DateTime parsedRaporTarihi;
            bool isDogumTarihiValid = DateTime.TryParse(dogumTarihi, out parsedDogumTarihi);
            bool isRaporTarihiValid = DateTime.TryParse(raporTarihi, out parsedRaporTarihi);

            if (!isRaporTarihiValid)
            {
                MessageBox.Show("Rapor Tarihi geçerli bir tarih formatında olmalı (YYYY-MM-DD HH:MM:SS)!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = @"
                        INSERT INTO HastaRapor (Ad, Soyad, DogumTarihi, RaporTarihi, RaporIcerigi, DoktorAdi, Tani)
                        VALUES (@Ad, @Soyad, @DogumTarihi, @RaporTarihi, @RaporIcerigi, @DoktorAdi, @Tani)";
                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ad", ad);
                        cmd.Parameters.AddWithValue("@Soyad", soyad);
                        cmd.Parameters.AddWithValue("@DogumTarihi", string.IsNullOrEmpty(dogumTarihi) ? (object)DBNull.Value : parsedDogumTarihi);
                        cmd.Parameters.AddWithValue("@RaporTarihi", parsedRaporTarihi);
                        cmd.Parameters.AddWithValue("@RaporIcerigi", string.IsNullOrEmpty(raporIcerigi) ? (object)DBNull.Value : raporIcerigi);
                        cmd.Parameters.AddWithValue("@DoktorAdi", string.IsNullOrEmpty(doktorAdi) ? (object)DBNull.Value : doktorAdi);
                        cmd.Parameters.AddWithValue("@Tani", string.IsNullOrEmpty(tani) ? (object)DBNull.Value : tani);
                        cmd.ExecuteNonQuery();
                        VeriYükle1();
                    }
                    MessageBox.Show("Rapor başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);// TextBox'ları temizle

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor ekleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Temizle()
        {
            guna2TextBox1.Clear();
            guna2TextBox2.Clear();
            guna2TextBox5.Clear();

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = guna2DataGridView1.SelectedRows[0];
                string id = selectedRow.Cells["ID"].Value?.ToString();

                string ad = guna2TextBox1.Text.Trim();
                string soyad = guna2TextBox2.Text.Trim();
                string dogumTarihi = guna2DateTimePicker1.Text.Trim();
                string raporTarihi = guna2DateTimePicker2.Text.Trim();
                string raporIcerigi = guna2TextBox5.Text.Trim();
                string doktorAdi = guna2ComboBox1.Text.Trim();
                string tani = guna2ComboBox2.Text.Trim();

                if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(soyad) || string.IsNullOrEmpty(raporTarihi))
                {
                    MessageBox.Show("Ad, Soyad ve Rapor Tarihi alanları zorunludur!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime parsedRaporTarihi;
                if (!DateTime.TryParse(raporTarihi, out parsedRaporTarihi))
                {
                    MessageBox.Show("Rapor Tarihi geçerli bir tarih formatında olmalı (YYYY-MM-DD HH:MM:SS)!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DateTime? parsedDogumTarihi = null;
                if (!string.IsNullOrEmpty(dogumTarihi) && DateTime.TryParse(dogumTarihi, out DateTime tempDogumTarihi))
                {
                    parsedDogumTarihi = tempDogumTarihi;
                }

                try
                {
                    using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=Hastalar;Uid=root;Pwd=;"))
                    {
                        conn.Open();
                        string updateQuery = @"
                    UPDATE HastaRapor 
                    SET Ad = @Ad, Soyad = @Soyad, DogumTarihi = @DogumTarihi, 
                        RaporTarihi = @RaporTarihi, RaporIcerigi = @RaporIcerigi, 
                        DoktorAdi = @DoktorAdi, Tani = @Tani 
                    WHERE ID = @ID";
                        using (MySqlCommand cmd = new MySqlCommand(updateQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@ID", id);
                            cmd.Parameters.AddWithValue("@Ad", ad);
                            cmd.Parameters.AddWithValue("@Soyad", soyad);
                            cmd.Parameters.AddWithValue("@DogumTarihi", parsedDogumTarihi.HasValue ? (object)parsedDogumTarihi : DBNull.Value);
                            cmd.Parameters.AddWithValue("@RaporTarihi", parsedRaporTarihi);
                            cmd.Parameters.AddWithValue("@RaporIcerigi", string.IsNullOrEmpty(raporIcerigi) ? (object)DBNull.Value : raporIcerigi);
                            cmd.Parameters.AddWithValue("@DoktorAdi", string.IsNullOrEmpty(doktorAdi) ? (object)DBNull.Value : doktorAdi);
                            cmd.Parameters.AddWithValue("@Tani", string.IsNullOrEmpty(tani) ? (object)DBNull.Value : tani);
                            cmd.ExecuteNonQuery();
                        }
                        MessageBox.Show("Rapor başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // DataGridView'i yenile
                        string selectQuery = "SELECT * FROM HastaRapor";
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(selectQuery, conn))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            guna2DataGridView1.DataSource = dt;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir satır seçin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = guna2DataGridView1.SelectedRows[0];

                    // TextBox'lara diğer sütunları aktar
                    guna2TextBox8.Text = selectedRow.Cells["ID"].Value?.ToString() ?? "";
                    guna2TextBox1.Text = selectedRow.Cells["Ad"].Value?.ToString() ?? "";
                    guna2TextBox2.Text = selectedRow.Cells["Soyad"].Value?.ToString() ?? "";
                    guna2DateTimePicker1.Text = selectedRow.Cells["DogumTarihi"].Value?.ToString() ?? "";
                    guna2DateTimePicker2.Text = selectedRow.Cells["RaporTarihi"].Value?.ToString() ?? "";
                    guna2TextBox5.Text = selectedRow.Cells["RaporIcerigi"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            { }

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            if (guna2DataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = guna2DataGridView1.SelectedRows[0];
                string id = selectedRow.Cells["ID"].Value?.ToString();

                if (string.IsNullOrEmpty(id))
                {
                    MessageBox.Show("Seçilen satırda ID bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult result = MessageBox.Show("Bu raporu silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        using (MySqlConnection conn = new MySqlConnection("Server=localhost;Database=Hastalar;Uid=root;Pwd=;"))
                        {
                            conn.Open();
                            string deleteQuery = "DELETE FROM HastaRapor WHERE ID = @ID";
                            using (MySqlCommand cmd = new MySqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@ID", id);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("Rapor başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // DataGridView'i yenile
                            string selectQuery = "SELECT * FROM HastaRapor";
                            using (MySqlDataAdapter adapter = new MySqlDataAdapter(selectQuery, conn))
                            {
                                DataTable dt = new DataTable();
                                adapter.Fill(dt);
                                guna2DataGridView1.DataSource = dt;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir satır seçin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO sifregiris (ad, sifre) VALUES (@ad, @sifre)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ad", guna2TextBox3.Text);
                        command.Parameters.AddWithValue("@sifre", guna2TextBox4.Text);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Kayıt başarıyla eklendi!");
                        guna2TextBox3.Clear();
                        guna2TextBox4.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE sifregiris SET Ad = @ad, Sifre = @sifre WHERE ID = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ad", guna2TextBox3.Text);
                        command.Parameters.AddWithValue("@sifre", guna2TextBox4.Text);
                        command.Parameters.AddWithValue("@id", Convert.ToInt32(guna2TextBoxID.Text));
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Kayıt başarıyla güncellendi!");
                        else
                            MessageBox.Show("Güncellenecek kayıt bulunamadı!");
                        guna2TextBox3.Clear();
                        guna2TextBox4.Clear();
                        guna2TextBoxID.Clear();
                        VeriYükle2();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void guna2DataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView2.SelectedRows.Count > 0)
                {
                    DataGridViewRow selectedRow = guna2DataGridView2.SelectedRows[0];

                    // TextBox'lara diğer sütunları aktar
                    guna2TextBoxID.Text = selectedRow.Cells["ID"].Value?.ToString() ?? "";
                    guna2TextBox3.Text = selectedRow.Cells["Ad"].Value?.ToString() ?? "";
                    guna2TextBox4.Text = selectedRow.Cells["Sifre"].Value?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            { }
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM sifregiris WHERE ID = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", Convert.ToInt32(guna2TextBoxID.Text));
                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Kayıt başarıyla silindi!");
                        else
                            MessageBox.Show("Silinecek kayıt bulunamadı!");
                        guna2TextBoxID.Clear();
                        guna2TextBox3.Clear();
                        guna2TextBox4.Clear();
                        VeriYükle2();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}

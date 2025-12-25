using Guna.UI2.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hasta_Takip_sistemi
{
    public partial class Login : Form
    {
        // MySQL bağlantı dizesi (XAMPP varsayılan ayarları)
        private string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
        public Login()
        {
            InitializeComponent();
            FormunTasarımı();
        }
        private void FormunTasarımı()
        {
            this.Size = new Size(1029, 546);
            this.StartPosition = FormStartPosition.CenterScreen;
            string DosyaYolu = Path.GetDirectoryName(Application.ExecutablePath);
            string Fotograf = Path.Combine(DosyaYolu, "Login", "1.png");
            if (File.Exists(Fotograf))
            {
                this.BackgroundImage = Image.FromFile(Fotograf);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string ad = guna2TextBox1.Text;
            string sifre = guna2TextBox2.Text;
            // Boş giriş kontrolü
            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Ad ve şifre alanları boş olamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    // Büyük-küçük harfe duyarlı arama için BINARY kullanılır
                    string query = "SELECT COUNT(*) FROM SifreGiris WHERE BINARY Ad = @Ad AND BINARY Sifre = @Sifre";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Ad", ad);
                        cmd.Parameters.AddWithValue("@Sifre", sifre);
                        long count = (long)cmd.ExecuteScalar();

                        // Hata ayıklama için giriş değerlerini logla
                        Console.WriteLine($"Girilen Ad: {ad}, Şifre: {sifre}, Eşleşme Sayısı: {count}"); if (count > 0)
                        {
                            MessageBox.Show("Başarılı", "Giriş", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Hide();
                            Ane_Menü Baslat = new Ane_Menü();
                            Baslat.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Ad veya şifre yanlış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

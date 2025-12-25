using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hasta_Takip_sistemi
{
    public partial class Baslangýc : Form
    {
        private DataGridView dataGridView1; // DataGridView tanýmlama
        private DataGridView dataGridView2; // DataGridView tanýmlama
        private string connectionString = "Server=localhost;Database=Hastalar;Uid=root;Pwd=;";
        public Baslangýc()
        {
            InitializeComponent();
            FormmunTasarýmý();
            CheckMySqlAndLoadData();
        }
        private async void FormmunTasarýmý()
        {
            this.Size = new Size( 750,400);
            // DataGridView'i programatik olarak oluþtur
            dataGridView1 = new DataGridView();
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Location = new System.Drawing.Point(12, 12);
            dataGridView1.Size = new System.Drawing.Size(760, 400);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false; // Yeni satýr eklemeyi kapat
            dataGridView1.ReadOnly = true; // Salt okunur yap
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // DataGridView'i programatik olarak oluþtur
            dataGridView2 = new DataGridView();
            dataGridView2.Name = "dataGridView1";
            dataGridView2.Location = new System.Drawing.Point(12, 12);
            dataGridView2.Size = new System.Drawing.Size(760, 400);
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.AllowUserToAddRows = false; // Yeni satýr eklemeyi kapat
            dataGridView2.ReadOnly = true; // Salt okunur yap
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Form ayarlarý
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(dataGridView1);
            this.Name = "Form1";
            this.Text = "Hasta Raporlarý";
            


            this.StartPosition = FormStartPosition.CenterScreen;
            string DosyaYolu = Path.GetDirectoryName(Application.ExecutablePath);
            string Fotograf = Path.Combine(DosyaYolu, "Baslangýc Foto", "1.png");
            if (File.Exists(Fotograf))
            {
                this.BackgroundImage = Image.FromFile(Fotograf);
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

        }
        
        private async void Baslangýc_Load(object sender, EventArgs e)
        {
            dataGridView1.Visible = false;
            await Task.Delay(2000);
            this.Hide();
            Login Baslat = new Login();
            Baslat.ShowDialog();
            this.Close();


        }
        private void CheckMySqlAndLoadData()
        {
            // MySQL servisini kontrol et
            bool isMySqlRunning = CheckMySqlService();

            if (!isMySqlRunning)
            {
                DialogResult result = MessageBox.Show(
                    "XAMPP'de MySQL servisi açýk deðil. Kontrol edin ve yeniden deneyin.\nXAMPP'ý açýp tekrar denemek ister misiniz?",
                    "MySQL Hatasý",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // XAMPP kontrol panelini aç (isteðe baðlý, manuel kontrol için)
                    System.Diagnostics.Process.Start("C:\\xampp\\xampp-control.exe");
                    return;
                }
                else
                {
                    MessageBox.Show("Uygulama kapatýlacak.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
            }

            // Veritabaný ve tabloyu oluþtur
            CreateDatabaseAndTable();

            // Verileri DataGridView'e yükle
            LoadDataToGridView();
        }

        private bool CheckMySqlService()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=;"))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void CreateDatabaseAndTable()
        {
            try
            {
                // Veritabanýný oluþtur
                using (MySqlConnection conn = new MySqlConnection("Server=localhost;Uid=root;Pwd=;"))
                {
                    conn.Open();
                    string createDbQuery = "CREATE DATABASE IF NOT EXISTS Hastalar";
                    using (MySqlCommand cmd = new MySqlCommand(createDbQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // HastaRapor tablosunu oluþtur
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string createTableQueryHastaRapor = @"
                        CREATE TABLE IF NOT EXISTS HastaRapor (
                            ID INT AUTO_INCREMENT PRIMARY KEY,
                            Ad VARCHAR(50) NOT NULL,
                            Soyad VARCHAR(50) NOT NULL,
                            DogumTarihi DATE,
                            RaporTarihi DATETIME NOT NULL,
                            RaporIcerigi TEXT,
                            DoktorAdi VARCHAR(100),
                            Tani VARCHAR(200)
                        )";
                    using (MySqlCommand cmd = new MySqlCommand(createTableQueryHastaRapor, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // SifreGiris tablosunu oluþtur
                    string createTableQuerySifre = @"
                        CREATE TABLE IF NOT EXISTS SifreGiris (
                            ID INT AUTO_INCREMENT PRIMARY KEY,
                            Ad VARCHAR(50) NOT NULL,
                            Sifre VARCHAR(50) NOT NULL
                        )";
                    using (MySqlCommand cmd = new MySqlCommand(createTableQuerySifre, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Örnek veriler (birden fazla Ad ve Sifre çifti)
                    string[,] sampleData = new string[,]
                    {
    { "Hemsire", "1234" },
    { "Doktor", "5678" },
    { "Asistan", "9012" }
                    };

                    // Her bir veri çifti için kontrol ve ekleme
                    for (int i = 0; i < sampleData.GetLength(0); i++)
                    {
                        string ad = sampleData[i, 0];
                        string sifre = sampleData[i, 1];
                        string checkQuerySifre = "SELECT COUNT(*) FROM SifreGiris WHERE BINARY Ad = @Ad AND BINARY Sifre = @Sifre";
                        using (MySqlCommand checkCmd = new MySqlCommand(checkQuerySifre, conn))
                        {
                            checkCmd.Parameters.AddWithValue("@Ad", ad);
                            checkCmd.Parameters.AddWithValue("@Sifre", sifre);
                            long count = (long)checkCmd.ExecuteScalar();

                            if (count == 0)
                            {
                                // Veri yoksa ekle
                                string insertSampleDataSifre = @"
                INSERT INTO SifreGiris (Ad, Sifre)
                VALUES (@Ad, @Sifre)";
                                using (MySqlCommand insertCmd = new MySqlCommand(insertSampleDataSifre, conn))
                                {
                                    insertCmd.Parameters.AddWithValue("@Ad", ad);
                                    insertCmd.Parameters.AddWithValue("@Sifre", sifre);
                                    insertCmd.ExecuteNonQuery();
                                    MessageBox.Show($"Örnek veri ({ad}, {sifre}) eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                }
                            }
                            else
                            {
                                MessageBox.Show($"{ad} ({sifre}) zaten SifreGiris tablosunda mevcut.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabaný/tablo oluþturma veya veri ekleme hatasý: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataToGridView()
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

                        // DataGridView'e verileri baðla
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                DialogResult result = MessageBox.Show(
                    "Veriler yüklenirken hata oluþtu: " + ex.Message + "\nYeniden denemek ister misiniz?",
                    "Hata",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Error);

                if (result == DialogResult.Yes)
                {
                    LoadDataToGridView(); // Yeniden dene
                }
                else
                {
                    MessageBox.Show("Veriler yüklenemedi. Uygulama devam edecek.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

    }
}

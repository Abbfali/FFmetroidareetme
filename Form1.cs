using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Stansiyaların adları (18 stansiya)
        string[] stansiyalar = {
            "Dərnəgül", "Azadlıq pr.", "Nəsimi", "Memar Əcəmi", "20 Yanvar", "İnşaatçılar",
            "Elmlər Akad.", "Nizami", "28 May", "Gənclik", "N. Nərimanov", "Ulduz",
            "Koroğlu", "Q. Qarayev", "Neftçilər", "X. Dostluğu", "Əhmədli", "H. Aslanov"
        };

        Panel[] stansiyaPanelleri;
        int hazirkiIndeks = 0;
        bool ireliGedir = true; // Qatarın hərəkət istiqaməti (true = H. Aslanova, false = Dərnəgülə)
        double balans = 0.0;
        int umumiSernisin = 0;
        double toplamGelir = 0.0;
        const double gedisHaqqi = 0.50;

        public Form1()
        {
            InitializeComponent();
        }

        // Form açılanda işləyir
        private void Form1_Load(object sender, EventArgs e)
        {
            // 18 stansiya panelini massivə yığırıq
            stansiyaPanelleri = new Panel[18];
            stansiyaPanelleri[0] = pnlStansiya1;
            stansiyaPanelleri[1] = pnlStansiya2;
            stansiyaPanelleri[2] = pnlStansiya3;
            stansiyaPanelleri[3] = pnlStansiya4;
            stansiyaPanelleri[4] = pnlStansiya5;
            stansiyaPanelleri[5] = pnlStansiya6;
            stansiyaPanelleri[6] = pnlStansiya7;
            stansiyaPanelleri[7] = pnlStansiya8;
            stansiyaPanelleri[8] = pnlStansiya9;
            stansiyaPanelleri[9] = pnlStansiya10;
            stansiyaPanelleri[10] = pnlStansiya11;
            stansiyaPanelleri[11] = pnlStansiya12;
            stansiyaPanelleri[12] = pnlStansiya13;
            stansiyaPanelleri[13] = pnlStansiya14;
            stansiyaPanelleri[14] = pnlStansiya15;
            stansiyaPanelleri[15] = pnlStansiya16;
            stansiyaPanelleri[16] = pnlStansiya17;
            stansiyaPanelleri[17] = pnlStansiya18;

            // İlk stansiya yaşıl rəngdə
            hazirkiIndeks = 0;
            stansiyaPanelleri[0].BackColor = Color.LimeGreen;

            // Qatarın hərəkət intervalı (1.5 saniyə)
            timerQatar.Interval = 1500;
        }

        // Qatarın stansiyalar üzrə gediş-gəliş hərəkəti
        private void timerQatar_Tick(object sender, EventArgs e)
        {
            // Bütün panelləri əvvəlcə boz rəngə qaytarırıq
            for (int i = 0; i < stansiyaPanelleri.Length; i++)
            {
                stansiyaPanelleri[i].BackColor = Color.LightGray;
            }

            // İstiqamətə görə indeksi artırırıq və ya azaldırıq
            if (ireliGedir)
            {
                hazirkiIndeks++;
                if (hazirkiIndeks >= stansiyalar.Length - 1)
                {
                    hazirkiIndeks = stansiyalar.Length - 1;
                    ireliGedir = false; // Son stansiyaya çatdı, indi geri qayıdacaq
                }
            }
            else
            {
                hazirkiIndeks--;
                if (hazirkiIndeks <= 0)
                {
                    hazirkiIndeks = 0;
                    ireliGedir = true; // İlk stansiyaya çatdı, yenidən irəli gedəcək
                }
            }

            // Qatarın olduğu stansiyanı yaşıl rənglə göstəririk
            stansiyaPanelleri[hazirkiIndeks].BackColor = Color.LimeGreen;

            string istiqamet = ireliGedir ? "H. Aslanov istiqaməti" : "Dərnəgül istiqaməti";
            lblHazirkiStansiya.Text = "Hazırkı stansiya: " + stansiyalar[hazirkiIndeks];
            lblStatusInfo.Text = "(Qatar " + stansiyalar[hazirkiIndeks] + " stansiyasındadır - " + istiqamet + ")";
        }

        // Qatarı başlat
        private void btnBaslat_Click(object sender, EventArgs e)
        {
            timerQatar.Start();
        }

        // Qatarı dayandır
        private void btnDayandir_Click(object sender, EventArgs e)
        {
            timerQatar.Stop();
        }

        // Balansı artır
        private void btnBalansArtir_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            double mebleg;
            if (double.TryParse(txtMebleg.Text, out mebleg) && mebleg > 0)
            {
                balans += mebleg;
                lblBalans.Text = "Balans: " + balans.ToString("0.00") + " AZN";
                txtMebleg.Clear();
            }
            else
            {
                errorProvider1.SetError(txtMebleg, "Düzgün müsbət məbləğ daxil edin!");
            }
        }

        // Turniketdən keçid
        private void btnTurniket_Click(object sender, EventArgs e)
        {
            if (balans <= 0 || balans < gedisHaqqi)
            {
                // Balans yoxdur — giriş qadağandır
                lblKecidStatus.Text = "Keçid: İCAZƏ VERİLMƏDİ (Balans yoxdur)";
                lblKecidStatus.ForeColor = Color.Red;

                MessageBox.Show("Balansınızda pul yoxdur və ya gediş haqqı (0.50 AZN) üçün kifayət etmir! Zəhmət olmasa balans artırın.",
                    "Giriş Qadağandır", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // Balans kifayətdir — girişə icazə verilir
                balans -= gedisHaqqi;
                umumiSernisin++;
                toplamGelir += gedisHaqqi;

                dgvHesabat.Rows.Add(stansiyalar[hazirkiIndeks], "0.50", DateTime.Now.ToLongTimeString());

                lblBalans.Text = "Balans: " + balans.ToString("0.00") + " AZN";
                lblUmumiSernisin.Text = "Ümumi Sərnişin: " + umumiSernisin;
                lblToplamGelir.Text = "Toplam Gəlir: " + toplamGelir.ToString("0.00") + " AZN";

                lblKecidStatus.Text = "Keçid: İCAZƏ VERİLDİ";
                lblKecidStatus.ForeColor = Color.Green;
            }
        }

        // Proqramdan çıxış
        private void btnCixis_Click(object sender, EventArgs e)
        {
            DialogResult cavab = MessageBox.Show("Proqramdan çıxmaq istədiyinizə əminsiniz?",
                "Çıxış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cavab == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlappyBirdWinForms
{
    public partial class Form1 : Form
    {
        //  Oyun değişkenleri
        int gravity = 1;       // Her karede kuşu aşağı çeken ivme
        int velocity = 0;      // Kuşun dikey hızı (negatif => yukarı)
        int pipeSpeed = 5;     // Boruların sola hızları (zorluk)
        int score = 0;         // Skor sayacı
        int gap = 160;         // Borular arasındaki boşluk (zorluk)
        bool gameOver = false; // Oyun bitti mi?
        bool passed = false;   // Bir boru çifti puanlandı mı?
        int groundHeight = 80; // Arka plandaki zemin bandının yüksekliği (60–100 arası dene)

        Random rnd = new Random();

        //  Ekrandaki nesneler 
        Timer gameTimer = new Timer();      // Oyun döngüsü (~50 FPS)
        PictureBox bird = new PictureBox(); // Kuş
        Panel pipeTop = new Panel();        // Üst boru
        Panel pipeBottom = new Panel();     // Alt boru
        Label scoreLabel = new Label();     // Skor yazısı
        Label infoLabel = new Label();      // Kontrol bilgisi

        public Form1()
        {
            InitializeComponent();

            //  Form temel ayarları 
            this.Text = "Flappy Bird (WinForms)";
            this.ClientSize = new Size(500, 700);
            this.BackColor = Color.SkyBlue;
            this.KeyPreview = true;     // Klavye olayları Form'a gelsin
            this.DoubleBuffered = true; // Titremeyi azalt
            this.MaximizeBox = false;

            //  Arka plan resmi 
            this.BackgroundImage = Image.FromFile(@"Assets\background.png");
            this.BackgroundImageLayout = ImageLayout.Stretch;

            //  Kuş 
            bird.Size = new Size(40, 40);
            bird.SizeMode = PictureBoxSizeMode.Zoom;   // Orantılı küçült
            bird.BackColor = Color.Transparent;
            bird.Image = Image.FromFile(@"Assets\bird.png");
            bird.Left = 120;
            bird.Top = this.ClientSize.Height / 2 - bird.Height / 2;

            // Borular 
            pipeTop.Width = 80;
            pipeTop.BackColor = Color.SeaGreen;

            pipeBottom.Width = 80;
            pipeBottom.BackColor = Color.SeaGreen;

            ResetPipes(); // İlk konum/yükseklikleri ayarla

            //  Skor ve bilgi yazıları
            scoreLabel.AutoSize = true;
            scoreLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            scoreLabel.ForeColor = Color.White;
            scoreLabel.BackColor = Color.Transparent;
            scoreLabel.Left = 10;
            scoreLabel.Top = 10;
            UpdateScoreText();

            infoLabel.AutoSize = true;
            infoLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            infoLabel.ForeColor = Color.White;
            infoLabel.BackColor = Color.Transparent;
            infoLabel.Text = "Zıplamak: SPACE / Mouse\nYeniden başlat: Space/Mouse";
            infoLabel.Left = 10;
            infoLabel.Top = 50;

            //  Oyun döngüsü (Timer) 
            gameTimer.Interval = 20;      // 20 ms ≈ 50 kare/sn
            gameTimer.Tick += GameLoop;   // Her tikte oyun mantığı çalışsın
            gameTimer.Start();

            //  Girdi olayları
            this.KeyDown += Form1_KeyDown;
            this.MouseDown += Form1_MouseDown;

            //  Nesneleri ekrana sırayla ekle (arkada borular, üstte kuş/yazılar) 
           
            this.Controls.Add(scoreLabel);
            this.Controls.Add(infoLabel);
            this.Controls.Add(pipeTop);
            this.Controls.Add(pipeBottom);
            this.Controls.Add(bird);
         
         
        }

        // Oyun döngüsü: fizik, hareket, skor, çarpışma
        void GameLoop(object sender, EventArgs e)
        {
            if (gameOver) return;

            // 1) Fizik: hız → konum; yerçekimi ekle
            bird.Top += velocity;
            velocity += gravity;

            // 2) Boruları sola kaydır
            pipeTop.Left -= pipeSpeed;
            pipeBottom.Left -= pipeSpeed;

            // 3) Ekrandan çıktıysa sağdan yeni boru getir
            if (pipeTop.Right < 0)
            {
                ResetPipes();
                passed = false; // yeni boru için skor bayrağını sıfırla
            }

            // 4) Skor: kuş boruyu geçtiyse +1
            if (!passed && pipeTop.Right < bird.Left)
            {
                passed = true;
                score++;
                UpdateScoreText();
            }

            // 5) Çarpışma kontrolü
            bool hitPipe =
                bird.Bounds.IntersectsWith(pipeTop.Bounds) ||
                bird.Bounds.IntersectsWith(pipeBottom.Bounds);

            bool hitTop = bird.Top < 0;

            // Arka plan zemin bandının üst çizgisi
            int groundY = this.ClientSize.Height - groundHeight;

            // Kuşun altı bu çizgiyi geçti mi?
            bool hitGround = bird.Bottom >= groundY;

            if (hitPipe || hitTop || hitGround)
            {
                if (hitGround) bird.Top = groundY - bird.Height; // yere “oturt”
                EndGame();
            }
        }

        void UpdateScoreText() => scoreLabel.Text = $"Skor: {score}";

        void EndGame()
        {
            gameOver = true;
            gameTimer.Stop();
            scoreLabel.Text = $"Skor: {score}   KAYBETTİN!!! ";
        }

        void ResetGame()
        {
            score = 0;
            velocity = 0;
            gameOver = false;
            passed = false;

            bird.Left = 120;
            bird.Top = this.ClientSize.Height / 2 - bird.Height / 2;

            ResetPipes();
            UpdateScoreText();
            gameTimer.Start();
        }

        // Boruların yüksekliğini/konumunu rastgele ayarla
        void ResetPipes()
        {
            int minTopH = 80;
            int maxTopH = 300;
            int topH = rnd.Next(minTopH, maxTopH);

            // Üst boru
            pipeTop.Height = topH;
            pipeTop.Left = this.ClientSize.Width + 50;
            pipeTop.Top = 0;

            // Alt boru (üstün altından gap kadar boşluk sonrası)
            int bottomTop = topH + gap;
            pipeBottom.Left = pipeTop.Left;
            pipeBottom.Top = bottomTop;

            // Artık ground paneli yok: form yüksekliği - groundHeight
            pipeBottom.Height = this.ClientSize.Height - groundHeight - bottomTop;

            if (pipeBottom.Height < 40) // güvenlik
                pipeBottom.Height = 40;
        }

        // Zıplama: hız yukarı yönde negatif değer alır
        void Jump()
        {
            if (gameOver) return;
            velocity = -12;
        }

        // Girdi kontrolleri
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (gameOver) ResetGame(); // Oyun bittiyse Space ile yeniden başlat
                else Jump();               // Devam ediyorsa zıpla
            }
            else if (e.KeyCode == Keys.R)
            {
                ResetGame();               // İstersen R de kalsın
            }
        }


        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (gameOver) ResetGame();     // Oyun bittiyse Mouse tık ile yeniden başlat
            else Jump();                   // Devam ediyorsa zıpla
        }

    }
}

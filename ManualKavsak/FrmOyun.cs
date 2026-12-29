using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ManualKavsak
{
    public partial class FrmOyun : Form
    {
        private int LaneOffset = 35;
        private int RoadHalf = 70;
        private int StopGap = 6;
        private int CarThickness = 34;
        private int CarLength = 58;
        private int CarSpacing = 14;
        private int AmbulanceLimit = 180;
        private int MaxCarsLevel1 = 14;
        private int MaxCarsLevel2 = 16;

        private static int North = 0;
        private static int South = 1;
        private static int East = 2;
        private static int West = 3;

        private DatabaseHelper dbManager;
        private int userId;
        private string username;
        private int level;
        private Random rnd = new Random();
        private List<Car> cars = new List<Car>();
        private bool[] green = new bool[4];
        private PictureBox[] pbBadges = new PictureBox[4];
        private Panel pnlKavsak;
        private Panel pnlKontrol;
        private Timer timerGame;
        private Timer timerSpawn;
        private Label lblBaslik;
        private Label lblYonlendirme;
        private Label lblSeviye;
        private Label lblKullanici;
        private Label lblPuan;
        private Label lblGecen;
        private Label lblBilgi;
        private Label lblAmbulans;
        private Label lblSeviyeAciklama;
        private Button btnDisaAktar;
        private Button btnMenu;
        private int score;
        private int carsPassed;
        private int tickCount;
        private bool roundOver;
        private string roundDate = "";

        public FrmOyun(int userId, string username, int level)
        {
            this.userId = userId;
            this.username = username;
            this.level = level;
            InitializeComponent();
            dbManager = new DatabaseHelper("manual_kavsak.db");
        }

        private int CenterX
        {
            get { return pnlKavsak.ClientSize.Width / 2; }
        }

        private int CenterY
        {
            get { return pnlKavsak.ClientSize.Height / 2; }
        }

        private void InitializeComponent()
        {
            pnlKavsak = new Panel();
            pnlKontrol = new Panel();
            timerGame = new Timer();
            timerSpawn = new Timer();
            lblBaslik = new Label();
            lblYonlendirme = new Label();
            lblSeviye = new Label();
            lblKullanici = new Label();
            lblPuan = new Label();
            lblGecen = new Label();
            lblBilgi = new Label();
            lblAmbulans = new Label();
            lblSeviyeAciklama = new Label();
            btnDisaAktar = new Button();
            btnMenu = new Button();
            pnlKontrol.SuspendLayout();
            SuspendLayout();

            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = UiTheme.MakeFont(18F, FontStyle.Bold);
            lblBaslik.ForeColor = UiTheme.Ink;
            lblBaslik.Location = new Point(16, 12);
            lblBaslik.Text = "Manual Kavşak - Seviye " + level;

            lblYonlendirme.AutoSize = true;
            lblYonlendirme.BackColor = Color.Transparent;
            lblYonlendirme.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            lblYonlendirme.ForeColor = Color.FromArgb(60, 60, 60);
            lblYonlendirme.Location = new Point(340, 20);
            lblYonlendirme.Text = "Işığı değiştirmek için yön levhasına tıklayın. Çarpışmalara ve araç yığılmasına izin vermeyin.";

            pnlKavsak.BackColor = UiTheme.Paper;
            pnlKavsak.BackgroundImage = UiTheme.GetImage("Sprites\\kavsak_zemin.png");
            pnlKavsak.BackgroundImageLayout = ImageLayout.Center;
            pnlKavsak.Location = new Point(16, 56);
            pnlKavsak.Size = new Size(720, 640);

            int cx = CenterX;
            int cy = CenterY;
            int genislik = pnlKavsak.ClientSize.Width;
            int yukseklik = pnlKavsak.ClientSize.Height;
            Point[] badgeLocations =
            {
                new Point(cx - 58, 14),
                new Point(cx - 58, yukseklik - 60),
                new Point(genislik - 132, cy - 23),
                new Point(16, cy - 23)
            };
            for (int i = 0; i < 4; i++)
            {
                PictureBox pb = new PictureBox();
                pb.Location = badgeLocations[i];
                pb.Size = new Size(116, 46);
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.BackColor = Color.Transparent;
                pb.Cursor = Cursors.Hand;
                pb.Image = UiTheme.GetImage(UiTheme.BadgeImagePath(i, green[i]));
                pb.Click += badge_Click;
                pbBadges[i] = pb;
                pnlKavsak.Controls.Add(pb);
            }

            pnlKontrol.BackColor = UiTheme.PaperLight;
            pnlKontrol.Location = new Point(752, 56);
            pnlKontrol.Size = new Size(292, 640);

            lblSeviye.AutoSize = true;
            lblSeviye.BackColor = Color.Transparent;
            lblSeviye.Font = UiTheme.MakeFont(12F, FontStyle.Bold);
            lblSeviye.ForeColor = UiTheme.Ink;
            lblSeviye.Location = new Point(18, 32);
            lblSeviye.Text = "Seviye: " + level;

            lblKullanici.AutoEllipsis = true;
            lblKullanici.BackColor = Color.Transparent;
            lblKullanici.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            lblKullanici.ForeColor = UiTheme.Ink;
            lblKullanici.Location = new Point(18, 62);
            lblKullanici.Size = new Size(254, 23);
            lblKullanici.Text = "Oyuncu: " + username;

            lblPuan.AutoSize = true;
            lblPuan.BackColor = Color.Transparent;
            lblPuan.Font = UiTheme.MakeFont(15F, FontStyle.Bold);
            lblPuan.ForeColor = UiTheme.Ink;
            lblPuan.Location = new Point(18, 102);
            lblPuan.Text = "Puan: 0";

            lblGecen.AutoSize = true;
            lblGecen.BackColor = Color.Transparent;
            lblGecen.Font = UiTheme.MakeFont(10.5F, FontStyle.Regular);
            lblGecen.ForeColor = UiTheme.Ink;
            lblGecen.Location = new Point(18, 142);
            lblGecen.Text = "Geçen Araç: 0";

            lblBilgi.BackColor = Color.Transparent;
            lblBilgi.Font = UiTheme.MakeFont(9F, FontStyle.Regular);
            lblBilgi.ForeColor = Color.FromArgb(70, 70, 70);
            lblBilgi.Location = new Point(18, 180);
            lblBilgi.Size = new Size(254, 70);
            lblBilgi.Text = "Işığı değiştirmek için yön levhasına tıklayın. Ambulansı kırmızı ışıkta bekletmeyin!";

            lblAmbulans.BackColor = Color.Transparent;
            lblAmbulans.Font = UiTheme.MakeFont(9.5F, FontStyle.Bold);
            lblAmbulans.ForeColor = UiTheme.AccentRed;
            lblAmbulans.Location = new Point(18, 266);
            lblAmbulans.Size = new Size(254, 40);
            lblAmbulans.Text = "";

            btnDisaAktar.Cursor = Cursors.Hand;
            btnDisaAktar.Enabled = false;
            btnDisaAktar.Location = new Point(18, 320);
            btnDisaAktar.Size = new Size(254, 46);
            btnDisaAktar.Text = "Raporu Dışa Aktar";
            btnDisaAktar.Click += btnDisaAktar_Click;

            btnMenu.Cursor = Cursors.Hand;
            btnMenu.Location = new Point(18, 378);
            btnMenu.Size = new Size(254, 42);
            btnMenu.Text = "Ana Menüye Dön";
            btnMenu.Click += btnMenu_Click;

            lblSeviyeAciklama.BackColor = Color.Transparent;
            lblSeviyeAciklama.Font = UiTheme.MakeFont(8.5F, FontStyle.Regular);
            lblSeviyeAciklama.ForeColor = Color.FromArgb(70, 70, 70);
            lblSeviyeAciklama.Location = new Point(18, 438);
            lblSeviyeAciklama.Size = new Size(254, 70);
            if (level == 1)
            {
                lblSeviyeAciklama.Text = "Seviye 1: Normal trafik akışı. Geçen her araç +10 puan kazandırır.";
            }
            else
            {
                lblSeviyeAciklama.Text = "Seviye 2: Araçlar daha sık gelir, ambulanslar da katılır. Ambulans +25 puan kazandırır; kırmızı ışıkta çok beklerse oyun biter.";
            }

            pnlKontrol.Controls.Add(lblSeviye);
            pnlKontrol.Controls.Add(lblKullanici);
            pnlKontrol.Controls.Add(lblPuan);
            pnlKontrol.Controls.Add(lblGecen);
            pnlKontrol.Controls.Add(lblBilgi);
            pnlKontrol.Controls.Add(lblAmbulans);
            pnlKontrol.Controls.Add(btnDisaAktar);
            pnlKontrol.Controls.Add(btnMenu);
            pnlKontrol.Controls.Add(lblSeviyeAciklama);
            pnlKontrol.ResumeLayout(false);

            timerGame.Interval = 20;
            timerGame.Tick += timerGame_Tick;
            timerSpawn.Interval = level == 1 ? 1450 : 900;
            timerSpawn.Tick += timerSpawn_Tick;

            BackColor = UiTheme.Paper;
            ClientSize = new Size(1060, 712);
            Controls.Add(lblBaslik);
            Controls.Add(lblYonlendirme);
            Controls.Add(pnlKavsak);
            Controls.Add(pnlKontrol);
            Font = UiTheme.MakeFont(9F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Load += FrmOyun_Load;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manual Kavşak - Seviye " + level;
            ResumeLayout(false);
            PerformLayout();
        }

        private void FrmOyun_Load(object sender, EventArgs e)
        {
            timerGame.Start();
            timerSpawn.Start();
        }

        private static bool IsPositive(int direction)
        {
            return direction == North || direction == West;
        }

        private static int Front(Car car)
        {
            if (car.Direction == East)
            {
                return car.X;
            }
            if (car.Direction == North)
            {
                return car.Y + car.Height;
            }
            if (car.Direction == South)
            {
                return car.Y;
            }
            return car.X + car.Width;
        }

        private int StopFront(int direction)
        {
            if (direction == East)
            {
                return CenterX + RoadHalf + StopGap;
            }
            if (direction == North)
            {
                return CenterY - RoadHalf - StopGap;
            }
            if (direction == South)
            {
                return CenterY + RoadHalf + StopGap;
            }
            return CenterX - RoadHalf - StopGap;
        }

        private bool PastStop(Car car)
        {
            int front = Front(car);
            int stop = StopFront(car.Direction);
            if (IsPositive(car.Direction))
            {
                return front > stop;
            }
            return front < stop;
        }

        private int GetAllowedMove(Car car)
        {
            int allowed = car.Speed;
            if (!green[car.Direction])
            {
                int front = Front(car);
                int stop = StopFront(car.Direction);
                if (IsPositive(car.Direction))
                {
                    if (front <= stop)
                    {
                        allowed = Math.Min(allowed, Math.Max(0, stop - front));
                    }
                }
                else
                {
                    if (front >= stop)
                    {
                        allowed = Math.Min(allowed, Math.Max(0, front - stop));
                    }
                }
            }
            foreach (Car other in cars)
            {
                if (other == car || other.Direction != car.Direction)
                {
                    continue;
                }
                int gap = IsPositive(car.Direction) ? Front(other) - Front(car) : Front(car) - Front(other);
                if (gap > 0)
                {
                    int free = gap - CarLength - CarSpacing;
                    allowed = Math.Min(allowed, Math.Max(0, free));
                }
            }
            return allowed;
        }

        private static void MoveCar(Car car, int distance)
        {
            if (distance <= 0)
            {
                return;
            }
            if (car.Direction == East)
            {
                car.X -= distance;
            }
            else if (car.Direction == North)
            {
                car.Y += distance;
            }
            else if (car.Direction == South)
            {
                car.Y -= distance;
            }
            else
            {
                car.X += distance;
            }
        }

        private void ToggleLight(int direction)
        {
            if (roundOver)
            {
                return;
            }
            green[direction] = !green[direction];
            pbBadges[direction].Image = UiTheme.GetImage(UiTheme.BadgeImagePath(direction, green[direction]));
        }

        private void badge_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 4; i++)
            {
                if (sender == pbBadges[i])
                {
                    ToggleLight(i);
                }
            }
        }

        private void timerSpawn_Tick(object sender, EventArgs e)
        {
            if (!Visible)
            {
                timerSpawn.Stop();
                timerGame.Stop();
                return;
            }
            if (roundOver)
            {
                return;
            }
            int direction = rnd.Next(4);
            bool ambulance = level == 2 && rnd.Next(100) < 25;
            SpawnCar(direction, ambulance);
        }

        private void SpawnCar(int direction, bool ambulance)
        {
            int width = pnlKavsak.ClientSize.Width;
            int height = pnlKavsak.ClientSize.Height;
            int entryFront = IsPositive(direction) ? 0 : (direction == South ? height : width);
            foreach (Car existing in cars)
            {
                if (existing.Direction != direction)
                {
                    continue;
                }
                int distance = IsPositive(direction) ? Front(existing) - entryFront : entryFront - Front(existing);
                if (distance < CarLength + CarSpacing + 6)
                {
                    return;
                }
            }

            Car car = new Car();
            car.Direction = direction;
            car.Ambulance = ambulance;
            car.Speed = ambulance ? 4 : 3;
            if (direction == East)
            {
                car.Width = CarLength;
                car.Height = CarThickness;
                car.X = width;
                car.Y = CenterY - LaneOffset - CarThickness / 2;
            }
            else if (direction == North)
            {
                car.Width = CarThickness;
                car.Height = CarLength;
                car.X = CenterX - LaneOffset - CarThickness / 2;
                car.Y = -CarLength;
            }
            else if (direction == South)
            {
                car.Width = CarThickness;
                car.Height = CarLength;
                car.X = CenterX + LaneOffset - CarThickness / 2;
                car.Y = height;
            }
            else
            {
                car.Width = CarLength;
                car.Height = CarThickness;
                car.X = -CarLength;
                car.Y = CenterY + LaneOffset - CarThickness / 2;
            }

            car.Picture = new PictureBox();
            car.Picture.Location = new Point(car.X, car.Y);
            car.Picture.Size = new Size(car.Width, car.Height);
            car.Picture.SizeMode = PictureBoxSizeMode.StretchImage;
            car.Picture.BackColor = Color.Transparent;
            if (ambulance)
            {
                car.ImageNormal = UiTheme.GetImage(UiTheme.AmbulanceImagePath(direction, false));
                car.ImageLight = UiTheme.GetImage(UiTheme.AmbulanceImagePath(direction, true));
                car.Picture.Image = car.ImageNormal;
            }
            else
            {
                bool vertical = direction == North || direction == South;
                int colorIndex = rnd.Next(7);
                car.Picture.Image = UiTheme.GetImage(UiTheme.CarImagePath(colorIndex, vertical));
            }
            pnlKavsak.Controls.Add(car.Picture);
            cars.Add(car);
        }

        private static bool CarsOverlap(Car a, Car b)
        {
            return a.X < b.X + b.Width && a.X + a.Width > b.X && a.Y < b.Y + b.Height && a.Y + a.Height > b.Y;
        }

        private void timerGame_Tick(object sender, EventArgs e)
        {
            if (!Visible)
            {
                timerGame.Stop();
                timerSpawn.Stop();
                return;
            }
            if (roundOver)
            {
                return;
            }
            tickCount++;
            bool ambulanceWaiting = false;
            foreach (Car car in cars)
            {
                int allowed = GetAllowedMove(car);
                if (car.Ambulance && !green[car.Direction] && !PastStop(car))
                {
                    if (allowed == 0)
                    {
                        car.WaitTicks++;
                        ambulanceWaiting = true;
                        if (car.WaitTicks >= AmbulanceLimit)
                        {
                            lblAmbulans.Text = "";
                            EndRound("Ambulans kırmızı ışıkta çok bekledi.");
                            return;
                        }
                    }
                }
                else
                {
                    car.WaitTicks = 0;
                }
                MoveCar(car, allowed);
                if (allowed > 0)
                {
                    car.Picture.Location = new Point(car.X, car.Y);
                }
                if (car.Ambulance)
                {
                    bool sirenOn = tickCount % 10 >= 5;
                    if (sirenOn != car.SirenOn)
                    {
                        car.SirenOn = sirenOn;
                        if (sirenOn)
                        {
                            car.Picture.Image = car.ImageLight;
                        }
                        else
                        {
                            car.Picture.Image = car.ImageNormal;
                        }
                    }
                }
            }
            lblAmbulans.Text = ambulanceWaiting ? "Dikkat! Ambulans kırmızı ışıkta bekliyor." : "";

            int zoneLeft = CenterX - RoadHalf;
            int zoneTop = CenterY - RoadHalf;
            int zoneRight = CenterX + RoadHalf;
            int zoneBottom = CenterY + RoadHalf;
            for (int i = cars.Count - 1; i >= 0; i--)
            {
                Car car = cars[i];
                if (car.X < zoneRight && car.X + car.Width > zoneLeft && car.Y < zoneBottom && car.Y + car.Height > zoneTop)
                {
                    car.Entered = true;
                }
                else if (car.Entered && !car.Scored)
                {
                    car.Scored = true;
                    carsPassed++;
                    score += car.Ambulance ? 25 : 10;
                    lblPuan.Text = "Puan: " + score;
                    lblGecen.Text = "Geçen Araç: " + carsPassed;
                }
                if (car.X + car.Width < 0 || car.X > pnlKavsak.ClientSize.Width || car.Y + car.Height < 0 || car.Y > pnlKavsak.ClientSize.Height)
                {
                    pnlKavsak.Controls.Remove(car.Picture);
                    car.Picture.Dispose();
                    cars.RemoveAt(i);
                }
            }

            for (int i = 0; i < cars.Count; i++)
            {
                for (int j = i + 1; j < cars.Count; j++)
                {
                    if (CarsOverlap(cars[i], cars[j]))
                    {
                        EndRound("Kaza! Araçlar çarpıştı.");
                        return;
                    }
                }
            }

            int maxCars = level == 1 ? MaxCarsLevel1 : MaxCarsLevel2;
            if (cars.Count >= maxCars)
            {
                EndRound("Trafik çok yoğunlaştı.");
            }
        }

        private void EndRound(string reason)
        {
            if (roundOver)
            {
                return;
            }
            roundOver = true;
            timerGame.Stop();
            timerSpawn.Stop();
            lblAmbulans.Text = "";
            foreach (Car car in cars)
            {
                car.Picture.Visible = false;
            }
            for (int i = 0; i < 4; i++)
            {
                pbBadges[i].Visible = false;
            }
            roundDate = dbManager.SaveScore(userId, level, score, carsPassed);
            btnDisaAktar.Enabled = true;
            pnlKavsak.BackgroundImage = UiTheme.GetImage("Sprites\\kavsak_bitti.png");
            MessageBox.Show("Oyun bitti!\n\nNeden: " + reason + "\nSeviye: " + level + "\nPuan: " + score + "\nGeçen araç: " + carsPassed + "\n\nPuanınız kaydedildi. Raporu dışa aktarmak için \"Raporu Dışa Aktar\" butonuna basın.", "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (!roundOver)
            {
                return;
            }
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Oyun Raporunu Kaydet";
                dialog.Filter = "Metin Dosyası (*.txt)|*.txt|CSV Dosyası (*.csv)|*.csv";
                dialog.FileName = "kavsak_raporu_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                try
                {
                    if (dialog.FileName.ToLower().EndsWith(".csv"))
                    {
                        string guvenliAd = username.Replace(",", " ").Replace(";", " ");
                        string[] satirlar =
                        {
                            "Tarih,Kullanıcı Adı,Seviye,Puan,Geçen Araç",
                            roundDate + "," + guvenliAd + "," + level + "," + score + "," + carsPassed
                        };
                        File.WriteAllLines(dialog.FileName, satirlar);
                    }
                    else
                    {
                        string[] metin =
                        {
                            "Tarih: " + roundDate,
                            "Kullanıcı Adı: " + username,
                            "Seviye: " + level,
                            "Puan: " + score,
                            "Geçen Araç: " + carsPassed
                        };
                        File.WriteAllLines(dialog.FileName, metin);
                    }
                    MessageBox.Show("Rapor kaydedildi:\n" + dialog.FileName, "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Rapor kaydedilirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            timerGame.Stop();
            timerSpawn.Stop();
            Close();
        }
    }
}

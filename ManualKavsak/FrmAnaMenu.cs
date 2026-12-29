using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManualKavsak
{
    public partial class FrmAnaMenu : Form
    {
        private int userId;
        private string username;
        private MenuStrip menuStrip;
        private Label lblBaslik;
        private Label lblKullanici;
        private Label lblAciklama;
        private Label lblAltBilgi;
        private Button btnSeviye1;
        private Button btnSeviye2;
        private Button btnIstatistik;

        public FrmAnaMenu(int userId, string username)
        {
            this.userId = userId;
            this.username = username;
            InitializeComponent();
            lblKullanici.Text = "Hoş geldiniz, " + username;
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            lblBaslik = new Label();
            lblKullanici = new Label();
            lblAciklama = new Label();
            lblAltBilgi = new Label();
            btnSeviye1 = new Button();
            btnSeviye2 = new Button();
            btnIstatistik = new Button();
            SuspendLayout();

            menuStrip.BackColor = Color.White;
            menuStrip.ForeColor = UiTheme.Ink;
            menuStrip.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            menuStrip.Location = new Point(0, 0);
            menuStrip.Size = new Size(700, 28);

            ToolStripMenuItem mnOyun = new ToolStripMenuItem("Oyun");
            ToolStripMenuItem mnSeviye1 = new ToolStripMenuItem("Seviye 1");
            ToolStripMenuItem mnSeviye2 = new ToolStripMenuItem("Seviye 2");
            ToolStripMenuItem mnIstatistik = new ToolStripMenuItem("İstatistikler");
            ToolStripMenuItem mnYardim = new ToolStripMenuItem("Yardım");
            ToolStripMenuItem mnHakkinda = new ToolStripMenuItem("Hakkında");
            ToolStripMenuItem mnCikis = new ToolStripMenuItem("Çıkış");

            mnSeviye1.Click += mnSeviye1_Click;
            mnSeviye2.Click += mnSeviye2_Click;
            mnIstatistik.Click += mnIstatistik_Click;
            mnHakkinda.Click += mnHakkinda_Click;
            mnCikis.Click += mnCikis_Click;
            mnOyun.DropDownItems.Add(mnSeviye1);
            mnOyun.DropDownItems.Add(mnSeviye2);
            mnYardim.DropDownItems.Add(mnHakkinda);
            menuStrip.Items.Add(mnOyun);
            menuStrip.Items.Add(mnIstatistik);
            menuStrip.Items.Add(mnYardim);
            menuStrip.Items.Add(mnCikis);

            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = UiTheme.MakeFont(24F, FontStyle.Bold);
            lblBaslik.ForeColor = UiTheme.Ink;
            lblBaslik.Location = new Point(40, 50);
            lblBaslik.Text = "Manual Kavşak";

            lblKullanici.AutoSize = true;
            lblKullanici.BackColor = Color.Transparent;
            lblKullanici.Font = UiTheme.MakeFont(11F, FontStyle.Regular);
            lblKullanici.ForeColor = UiTheme.Ink;
            lblKullanici.Location = new Point(42, 104);
            lblKullanici.Text = "Hoş geldiniz";

            lblAciklama.AutoSize = true;
            lblAciklama.BackColor = Color.Transparent;
            lblAciklama.Font = UiTheme.MakeFont(9.5F, FontStyle.Regular);
            lblAciklama.ForeColor = Color.FromArgb(60, 60, 60);
            lblAciklama.Location = new Point(42, 136);
            lblAciklama.Text = "Seviye 1'de trafik normal akar; Seviye 2'de araçlar daha sık gelir, ambulanslar da katılır.";

            btnSeviye1.Cursor = Cursors.Hand;
            btnSeviye1.Location = new Point(55, 182);
            btnSeviye1.Size = new Size(280, 85);
            btnSeviye1.Text = "Seviye 1";
            btnSeviye1.Click += btnSeviye1_Click;

            btnSeviye2.Cursor = Cursors.Hand;
            btnSeviye2.Location = new Point(365, 182);
            btnSeviye2.Size = new Size(280, 85);
            btnSeviye2.Text = "Seviye 2";
            btnSeviye2.Click += btnSeviye2_Click;

            btnIstatistik.Cursor = Cursors.Hand;
            btnIstatistik.Location = new Point(210, 296);
            btnIstatistik.Size = new Size(280, 55);
            btnIstatistik.Text = "İstatistikler";
            btnIstatistik.Click += btnIstatistik_Click;

            lblAltBilgi.AutoSize = true;
            lblAltBilgi.BackColor = Color.Transparent;
            lblAltBilgi.Font = UiTheme.MakeFont(9F, FontStyle.Regular);
            lblAltBilgi.ForeColor = Color.FromArgb(60, 60, 60);
            lblAltBilgi.Location = new Point(96, 382);
            lblAltBilgi.Text = "Seviye 1: Normal trafik (+10 puan)   |   Seviye 2: Yoğun trafik, ambulans +25 puan";

            BackColor = UiTheme.Paper;
            ClientSize = new Size(700, 430);
            Controls.Add(menuStrip);
            Controls.Add(lblBaslik);
            Controls.Add(lblKullanici);
            Controls.Add(lblAciklama);
            Controls.Add(btnSeviye1);
            Controls.Add(btnSeviye2);
            Controls.Add(btnIstatistik);
            Controls.Add(lblAltBilgi);
            Font = UiTheme.MakeFont(9F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manual Kavşak - Ana Menü";
            ResumeLayout(false);
            PerformLayout();
        }

        private void StartGame(int level)
        {
            FrmOyun oyun = new FrmOyun(userId, username, level);
            oyun.ShowDialog();
        }

        private void OpenStatistics()
        {
            FrmIstatistik istatistik = new FrmIstatistik(userId, username);
            istatistik.ShowDialog(this);
        }

        private void btnSeviye1_Click(object sender, EventArgs e)
        {
            StartGame(1);
        }

        private void btnSeviye2_Click(object sender, EventArgs e)
        {
            StartGame(2);
        }

        private void btnIstatistik_Click(object sender, EventArgs e)
        {
            OpenStatistics();
        }

        private void mnSeviye1_Click(object sender, EventArgs e)
        {
            StartGame(1);
        }

        private void mnSeviye2_Click(object sender, EventArgs e)
        {
            StartGame(2);
        }

        private void mnIstatistik_Click(object sender, EventArgs e)
        {
            OpenStatistics();
        }

        private void mnHakkinda_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Manual Kavşak'ta dört yönlü bir kavşağın ışıklarını yönetirsiniz. Amaç, araçları çarpıştırmadan güvenle geçirmek.\n\nIşığı değiştirmek için Kuzey, Güney, Doğu ya da Batı yön levhasına tıklayın. Araçların çarpışmasına ve aşırı yığılmasına izin vermeyin. Seviye 2'de ambulanslar kırmızı ışıkta çok beklerse oyun biter.", "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnCikis_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

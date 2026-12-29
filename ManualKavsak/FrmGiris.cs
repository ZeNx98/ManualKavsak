using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManualKavsak
{
    public partial class FrmGiris : Form
    {
        private DatabaseHelper dbManager;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblKullaniciAdi;
        private Label lblSifre;
        private TextBox txtKullaniciAdi;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnKayitOl;

        public FrmGiris()
        {
            InitializeComponent();
            dbManager = new DatabaseHelper("manual_kavsak.db");
        }

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblAltBaslik = new Label();
            lblKullaniciAdi = new Label();
            lblSifre = new Label();
            txtKullaniciAdi = new TextBox();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnKayitOl = new Button();
            SuspendLayout();

            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = UiTheme.MakeFont(24F, FontStyle.Bold);
            lblBaslik.ForeColor = UiTheme.Ink;
            lblBaslik.Location = new Point(88, 24);
            lblBaslik.Text = "Manual Kavşak";

            lblAltBaslik.AutoSize = true;
            lblAltBaslik.BackColor = Color.Transparent;
            lblAltBaslik.Font = UiTheme.MakeFont(9.5F, FontStyle.Regular);
            lblAltBaslik.ForeColor = Color.FromArgb(60, 60, 60);
            lblAltBaslik.Location = new Point(74, 76);
            lblAltBaslik.Text = "Trafik ışıklarını yönet, araçları güvenle geçir!";

            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.BackColor = Color.Transparent;
            lblKullaniciAdi.Font = UiTheme.MakeFont(10F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = UiTheme.Ink;
            lblKullaniciAdi.Location = new Point(65, 123);
            lblKullaniciAdi.Text = "Kullanıcı Adı:";

            txtKullaniciAdi.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            txtKullaniciAdi.Location = new Point(185, 119);
            txtKullaniciAdi.Size = new Size(190, 27);

            lblSifre.AutoSize = true;
            lblSifre.BackColor = Color.Transparent;
            lblSifre.Font = UiTheme.MakeFont(10F, FontStyle.Bold);
            lblSifre.ForeColor = UiTheme.Ink;
            lblSifre.Location = new Point(65, 164);
            lblSifre.Text = "Şifre:";

            txtSifre.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            txtSifre.Location = new Point(185, 160);
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(190, 27);

            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Location = new Point(75, 218);
            btnGiris.Size = new Size(135, 42);
            btnGiris.Text = "Giriş Yap";
            btnGiris.Click += btnGiris_Click;

            btnKayitOl.Cursor = Cursors.Hand;
            btnKayitOl.Location = new Point(230, 218);
            btnKayitOl.Size = new Size(135, 42);
            btnKayitOl.Text = "Kayıt Ol";
            btnKayitOl.Click += btnKayitOl_Click;

            AcceptButton = btnGiris;
            BackColor = UiTheme.Paper;
            ClientSize = new Size(440, 290);
            Controls.Add(lblBaslik);
            Controls.Add(lblAltBaslik);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblSifre);
            Controls.Add(txtSifre);
            Controls.Add(btnGiris);
            Controls.Add(btnKayitOl);
            Font = UiTheme.MakeFont(9F, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manual Kavşak - Giriş";
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int userId = dbManager.LoginUser(kullaniciAdi, sifre);
            if (userId == 0)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı.", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            FrmAnaMenu anaMenu = new FrmAnaMenu(userId, kullaniciAdi);
            anaMenu.ShowDialog();
            Close();
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullaniciAdi.Text;
            string sifre = txtSifre.Text;
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!dbManager.RegisterUser(kullaniciAdi, sifre))
            {
                MessageBox.Show("Bu kullanıcı adı zaten kayıtlı.", "Kayıt Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Kayıt tamamlandı. Artık giriş yapabilirsiniz.", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtSifre.Clear();
        }
    }
}

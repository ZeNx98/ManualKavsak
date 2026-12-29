using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ManualKavsak
{
    public partial class FrmIstatistik : Form
    {
        private DatabaseHelper dbManager;
        private int userId;
        private string username;
        private Label lblBaslik;
        private Label lblOzet;
        private DataGridView dgvPuanlar;
        private Chart chartPuanlar;

        public FrmIstatistik(int userId, string username)
        {
            this.userId = userId;
            this.username = username;
            InitializeComponent();
            dbManager = new DatabaseHelper("manual_kavsak.db");
            lblBaslik.Text = "İstatistikler - " + username;
            LoadStatistics();
        }

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblOzet = new Label();
            dgvPuanlar = new DataGridView();
            chartPuanlar = new Chart();
            ((System.ComponentModel.ISupportInitialize)(dgvPuanlar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(chartPuanlar)).BeginInit();
            SuspendLayout();

            lblBaslik.AutoSize = true;
            lblBaslik.BackColor = Color.Transparent;
            lblBaslik.Font = UiTheme.MakeFont(18F, FontStyle.Bold);
            lblBaslik.ForeColor = UiTheme.Ink;
            lblBaslik.Location = new Point(20, 12);
            lblBaslik.Text = "İstatistikler";

            lblOzet.AutoSize = true;
            lblOzet.BackColor = Color.Transparent;
            lblOzet.Font = UiTheme.MakeFont(10F, FontStyle.Regular);
            lblOzet.ForeColor = Color.FromArgb(60, 60, 60);
            lblOzet.Location = new Point(22, 49);
            lblOzet.Text = "Toplam oyun: 0";

            dgvPuanlar.AllowUserToAddRows = false;
            dgvPuanlar.AllowUserToDeleteRows = false;
            dgvPuanlar.AllowUserToResizeRows = false;
            dgvPuanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvPuanlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPuanlar.BackgroundColor = UiTheme.PaperLight;
            dgvPuanlar.Location = new Point(20, 84);
            dgvPuanlar.MultiSelect = false;
            dgvPuanlar.ReadOnly = true;
            dgvPuanlar.RowHeadersVisible = false;
            dgvPuanlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPuanlar.Size = new Size(420, 576);

            chartPuanlar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartPuanlar.BackColor = UiTheme.PaperLight;
            chartPuanlar.Location = new Point(455, 84);
            chartPuanlar.Size = new Size(525, 576);
            ChartArea alan = new ChartArea("PuanAlani");
            chartPuanlar.ChartAreas.Add(alan);
            chartPuanlar.ChartAreas[0].AxisY.Minimum = 0;

            BackColor = UiTheme.Paper;
            ClientSize = new Size(1000, 680);
            Controls.Add(lblBaslik);
            Controls.Add(lblOzet);
            Controls.Add(dgvPuanlar);
            Controls.Add(chartPuanlar);
            Font = UiTheme.MakeFont(9.5F, FontStyle.Regular);
            MinimumSize = new Size(1020, 720);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manual Kavşak - İstatistikler";
            ((System.ComponentModel.ISupportInitialize)(dgvPuanlar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(chartPuanlar)).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void LoadStatistics()
        {
            DataTable tablo = dbManager.GetScores(userId);
            dgvPuanlar.DataSource = tablo;
            dgvPuanlar.Columns[0].FillWeight = 140F;
            dgvPuanlar.Columns[1].FillWeight = 70F;
            dgvPuanlar.Columns[2].FillWeight = 60F;
            dgvPuanlar.Columns[3].FillWeight = 80F;
            chartPuanlar.Series.Clear();

            Series seviye1 = chartPuanlar.Series.Add("Seviye 1");
            seviye1.ChartType = SeriesChartType.Column;
            Series seviye2 = chartPuanlar.Series.Add("Seviye 2");
            seviye2.ChartType = SeriesChartType.Column;

            int sira = 0;
            int seviye1Adet = 0;
            int seviye2Adet = 0;
            foreach (DataRow satir in tablo.Rows)
            {
                sira++;
                int seviye = int.Parse(satir["Seviye"].ToString());
                int puan = int.Parse(satir["Puan"].ToString());

                seviye1.Points.AddXY(sira, seviye == 1 ? puan : 0);
                seviye2.Points.AddXY(sira, seviye == 2 ? puan : 0);

                if (seviye == 1)
                {
                    seviye1Adet++;
                }
                else
                {
                    seviye2Adet++;
                }
            }

            if (sira > 0)
            {
                lblOzet.Text = "Toplam oyun: " + sira + "   |   Seviye 1: " + seviye1Adet + "   |   Seviye 2: " + seviye2Adet;
            }
            else
            {
                lblOzet.Text = "Henüz kayıtlı oyun yok.";
            }
        }
    }
}

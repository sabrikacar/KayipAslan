using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KayipAslan
{
    public class StatsForm : Form
    {
        public StatsForm(int userId)
        {
            Text = "Puan Grafiği ve Kayıtlar";
            ClientSize = new Size(560, 420);
            StartPosition = FormStartPosition.CenterParent;

            var grafik = new Chart { Dock = DockStyle.Fill };
            grafik.ChartAreas.Add("alan");
            grafik.Titles.Add("Oynadığın her oyunun puanı");
            var seri = new Series("Puan") { ChartType = SeriesChartType.Column };
            grafik.Series.Add(seri);

            DataTable tablo = Db.Tablo("SELECT Tarih, Points FROM Scores WHERE UserId=@0 ORDER BY Id", userId);
            foreach (DataRow r in tablo.Rows)
            {
                string tarih = r["Tarih"] == DBNull.Value ? "" : r["Tarih"].ToString();
                int puan = r["Points"] == DBNull.Value ? 0 : Convert.ToInt32(r["Points"]);
                seri.Points.AddXY(tarih, puan);
            }

            var liste = new ListBox { Dock = DockStyle.Bottom, Height = 110 };
            var btnDosya = new Button { Text = "oyun_kaydi.txt dosyasını oku", Dock = DockStyle.Bottom, Height = 32 };
            btnDosya.Click += (s, e) =>
            {
                if (!File.Exists("oyun_kaydi.txt"))
                {
                    MessageBox.Show("Henüz kayıt dosyası yok.");
                    return;
                }

                liste.Items.Clear();
                liste.Items.AddRange(File.ReadAllLines("oyun_kaydi.txt"));
            };

            Controls.Add(btnDosya);
            Controls.Add(liste);
            Controls.Add(grafik);
        }
    }
}

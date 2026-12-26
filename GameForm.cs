using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace KayipAslan
{
    public class GameForm : Form
    {
        public int Puan;
        int userId, seviye, hak, kx, ky;
        string userName;

        Label lblHak = new Label
        {
            Dock = DockStyle.Top,
            Height = 32,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12, FontStyle.Bold)
        };

        public GameForm(int id, string ad, int seviye)
        {
            userId = id;
            userName = ad;
            this.seviye = seviye;
            int n = seviye == 1 ? 5 : 7;
            hak = 6;

            var rnd = new Random();
            kx = rnd.Next(n);
            ky = rnd.Next(n);

            Text = "Kayıp Aslan - Seviye " + seviye;
            ClientSize = new Size(70 * n, 70 * n + 32);
            StartPosition = FormStartPosition.CenterParent;
            lblHak.Text = "Kalan hak: " + hak;

            var tablo = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = n, ColumnCount = n };
            for (int i = 0; i < n; i++)
            {
                tablo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / n));
                tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / n));
            }

            for (int y = 0; y < n; y++)
            {
                for (int x = 0; x < n; x++)
                {
                    var b = new Button
                    {
                        Text = "?",
                        Dock = DockStyle.Fill,
                        Tag = new Point(x, y),
                        Font = new Font("Segoe UI", 12, FontStyle.Bold)
                    };
                    b.Click += Tikla;
                    tablo.Controls.Add(b, x, y);
                }
            }

            Controls.Add(tablo);
            Controls.Add(lblHak);
        }

        void Tikla(object s, EventArgs e)
        {
            var b = (Button)s;
            if (b.Text != "?") return;

            var p = (Point)b.Tag;
            int uzaklik = Math.Abs(p.X - kx) + Math.Abs(p.Y - ky);

            hak--;
            lblHak.Text = "Kalan hak: " + hak;

            if (uzaklik == 0)
            {
                b.Text = "🦁";
                b.Font = new Font("Segoe UI Emoji", 26, FontStyle.Regular);
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.Padding = new Padding(0);
                b.BackColor = Color.LimeGreen;

                Bitir(true);
                return;
            }


            b.Text = uzaklik.ToString();
            b.BackColor = uzaklik <= 1 ? Color.Red
                        : uzaklik <= 3 ? Color.Orange
                        : uzaklik <= 5 ? Color.Gold
                        : Color.LightSkyBlue;

            if (hak == 0)
                Bitir(false);
        }

        void Bitir(bool kazandi)
        {
            Puan = kazandi ? (hak + 1) * 10 * seviye : 0;

            Db.Calistir(
                "INSERT INTO Scores(UserId, Level, Points, Tarih) VALUES(@0,@1,@2,@3)",
                userId, seviye, Puan, DateTime.Now.ToString("dd.MM HH:mm")
            );

            File.AppendAllText(
                "oyun_kaydi.txt",
                DateTime.Now.ToString("dd.MM.yyyy HH:mm") + ";" + userName + ";Seviye " + seviye + ";" + Puan + Environment.NewLine
            );

            MessageBox.Show(kazandi
                ? "Aslanı buldun! Puan: " + Puan
                : "Hakların bitti. Aslan " + (ky + 1) + ". satır, " + (kx + 1) + ". sütundaydı.");

            Close();
        }
    }
}

using System;
using System.Drawing;
using System.Windows.Forms;

namespace KayipAslan
{
    public class MainForm : Form
    {
        int userId, sonPuan;
        string userName;
        Label lblBilgi = new Label { AutoSize = true, Font = new Font("Segoe UI", 12) };

        public MainForm(int id, string ad)
        {
            userId = id;
            userName = ad;
            Text = "Kayıp Aslan - Ana Menü";
            ClientSize = new Size(320, 280);
            StartPosition = FormStartPosition.CenterScreen;

            var btn1 = new Button { Text = "Seviye 1 (5x5)", Width = 250, Height = 35 };
            var btn2 = new Button { Text = "Seviye 2 (7x7)", Width = 250, Height = 35 };
            btn1.Click += (s, e) => Oyna(1);
            btn2.Click += (s, e) => Oyna(2);

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(30, 40, 0, 0)
            };
            panel.Controls.AddRange(new Control[] { lblBilgi, btn1, btn2 });
            Controls.Add(panel);

            var oyun = new ToolStripMenuItem("Oyun");
            oyun.DropDownItems.Add("Seviye 1 (5x5)", null, (s, e) => Oyna(1));
            oyun.DropDownItems.Add("Seviye 2 (7x7)", null, (s, e) => Oyna(2));
            oyun.DropDownItems.Add("Oturumu Kapat", null, (s, e) => Close());

            var rapor = new ToolStripMenuItem("Rapor");
            rapor.DropDownItems.Add("Grafik ve Kayıtlar", null, (s, e) =>
            {
                using (var stats = new StatsForm(userId))
                    stats.ShowDialog();
            });

            var yardim = new ToolStripMenuItem("Yardım");
            yardim.DropDownItems.Add("Nasıl Oynanır?", null, (s, e) => MessageBox.Show(
                "Aslan gizli bir karede saklanıyor.\n" +
                "Bir kareye tıklayınca aslana uzaklığı görürsün (0 = buldun).\n" +
                "Kırmızı/turuncu = yakın, mavi = uzak.\n" +
                "6 hakkın bitmeden aslanı bul!\n" +
                "Puan = (kalan hak + 1) x 10 x seviye"));

            var menu = new MenuStrip();
            menu.Items.AddRange(new ToolStripItem[] { oyun, rapor, yardim });
            MainMenuStrip = menu;
            Controls.Add(menu);

            Yenile();
        }

        void Oyna(int seviye)
        {
            if (seviye == 2 && Convert.ToInt32(Db.TekDeger(
                "SELECT COUNT(*) FROM Scores WHERE UserId=@0 AND Level=1 AND Points>0", userId)) == 0)
            {
                MessageBox.Show("Seviye 2 kilitli! Önce Seviye 1'i kazan.");
                return;
            }

            using (var oyun = new GameForm(userId, userName, seviye))
            {
                oyun.ShowDialog();
                sonPuan = oyun.Puan;
            }
            Yenile();
        }

        void Yenile()
        {
            object toplam = Db.TekDeger("SELECT IFNULL(SUM(Points),0) FROM Scores WHERE UserId=@0", userId);
            lblBilgi.Text = "Hoş geldin " + userName + "\nSon oyun puanı: " + sonPuan + "\nToplam puan: " + toplam;
        }
    }
}

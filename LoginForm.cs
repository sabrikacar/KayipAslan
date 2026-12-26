using System;
using System.Drawing;
using System.Windows.Forms;

namespace KayipAslan
{
    public class LoginForm : Form
    {
        private readonly TextBox txtAd = new TextBox
        {
            Width = 200
        };

        private readonly TextBox txtSifre = new TextBox
        {
            Width = 200,
            UseSystemPasswordChar = true
        };

        public LoginForm()
        {
            Text = "Kayıp Aslan - Giriş";
            ClientSize = new Size(260, 210);
            StartPosition = FormStartPosition.CenterScreen;

            var btnGiris = new Button
            {
                Text = "Giriş Yap",
                Width = 200
            };

            var btnKayit = new Button
            {
                Text = "Kayıt Ol",
                Width = 200
            };

            btnGiris.Click += Giris;
            btnKayit.Click += Kayit;

            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(25, 15, 0, 0)
            };

            panel.Controls.AddRange(new Control[]
            {
                new Label
                {
                    Text = "Kullanıcı adı",
                    AutoSize = true
                },

                txtAd,

                new Label
                {
                    Text = "Şifre",
                    AutoSize = true
                },

                txtSifre,

                btnGiris,
                btnKayit
            });

            Controls.Add(panel);
        }

        // Kullanıcı giriş işlemi.
        private void Giris(object sender, EventArgs e)
        {
            string kullaniciAdi = txtAd.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(
                    "Kullanıcı adı ve şifre boş olamaz!"
                );
                return;
            }

            try
            {
                object id = Db.TekDeger(
                    "SELECT Id FROM Users WHERE Ad=@0 AND Sifre=@1",
                    kullaniciAdi,
                    Db.Hash(sifre)
                );

                if (id == null || id == DBNull.Value)
                {
                    MessageBox.Show(
                        "Kullanıcı adı veya şifre hatalı!"
                    );
                    return;
                }

                int kullaniciId = Convert.ToInt32(id);

                Hide();

                try
                {
                    using (var mainForm = new MainForm(
                        kullaniciId, kullaniciAdi))
                    {
                        mainForm.ShowDialog();
                    }
                }
                finally
                {
                    txtSifre.Clear();
                    Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Giriş sırasında hata oluştu:\n" + ex.Message
                );
            }
        }

        // Yeni kullanıcı kayıt işlemi.
        private void Kayit(object sender, EventArgs e)
        {
            string kullaniciAdi = txtAd.Text.Trim();
            string sifre = txtSifre.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show(
                    "Kullanıcı adı ve şifre boş olamaz!"
                );
                return;
            }

            try
            {
                object mevcut = Db.TekDeger(
                    "SELECT COUNT(*) FROM Users WHERE Ad=@0",
                    kullaniciAdi
                );

                if (Convert.ToInt32(mevcut) > 0)
                {
                    MessageBox.Show(
                        "Bu kullanıcı adı zaten var!"
                    );
                    return;
                }

                Db.Calistir(
                    "INSERT INTO Users(Ad, Sifre) VALUES(@0, @1)",
                    kullaniciAdi,
                    Db.Hash(sifre)
                );

                MessageBox.Show(
                    "Kayıt başarılı, şimdi giriş yapabilirsin."
                );

                txtSifre.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kayıt sırasında hata oluştu:\n" + ex.Message
                );
            }
        }
    }
}

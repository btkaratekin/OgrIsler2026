using OgrIsler2026.WinUI.Model;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace OgrIsler2026.WinUI.Formlar
{
    public partial class KullaniciGiris : Form
    {
        public KullaniciGiris()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string kullaniciadi = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();
            if((string.IsNullOrEmpty(kullaniciadi)) || (string.IsNullOrEmpty(sifre)))
            {
                MessageBox.Show("Kullanıcı Adı yada Şifre Boş Geçilemez.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                using (OgrIsler2026Entities db = new OgrIsler2026Entities())
                {
                   Kullanici kullanici = db.Kullanicilar.Where(x => x.Kadi == kullaniciadi && x.Sifre == sifre).FirstOrDefault();

                    if (kullanici == null)
                    {
                        MessageBox.Show("Hatalı Kullanıcı Adı yada Şifre", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        //MessageBox.Show("Giriş Başarılı\nGiriş Yapan Kullanıcı:" + kullanici.Id, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AnaEkran anaEkran = new AnaEkran();
                        this.Hide();
                        anaEkran.Show();
                    }
                }
                

            }


        }
    }
}

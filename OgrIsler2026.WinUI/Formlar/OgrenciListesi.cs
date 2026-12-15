using OgrIsler2026.WinUI.Model;
using OgrIsler2026.WinUI.Model.ViewModel;
using OgrIsler2026.WinUI.OgrIsler2026DataSetTableAdapters;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OgrIsler2026.WinUI.Formlar
{
    public partial class OgrenciListesi : Form
    {
        public OgrenciListesi()
        {
            InitializeComponent();
        }

        private void OgrenciListesi_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = KayitliOgrenciler();
            label2.Text = dataGridView1.Rows.Count.ToString();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string OgrenciNo = maskedTextBox1.Text;

            OgrenciListeViewModel ArananOgrenci = KayitliOgrenciler().Where(x => x.OgrNo == OgrenciNo).FirstOrDefault();
            if (ArananOgrenci == null)
            {
                MessageBox.Show("Girmiş Olduğunuz Öğrenci Numarasına Sahip Bir Öğrenci Bulunamadı.", "Hata", MessageBoxButtons.OK);
            }
            else
            {
                dataGridView1.DataSource = new List<OgrenciListeViewModel>() { ArananOgrenci };
            }

        }

        List<OgrenciListeViewModel> KayitliOgrenciler()
        {
            List<OgrenciListeViewModel> Ogrenciler;
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                Ogrenciler = db.OkulBilgileri.Select(x => new OgrenciListeViewModel()
                {
                    OgrNo = x.OgrNo,
                    Adi = x.KisiselBilgi.Adi,
                    Soyadi = x.KisiselBilgi.Soyadi,
                    AdiSoyadi = x.KisiselBilgi.Adi + " " + x.KisiselBilgi.Soyadi,
                    BolumAdi = x.Program.Bolum.BAdi,
                    ProgramKodu = x.Program.PKodu,
                    ProgramAdi = x.Program.PAdi,
                    Sinif = x.Sinif,
                    DanismanKodu = x.DKodu,
                    DanismanAdiSoyadi = x.Danisman.DAdi + " " + x.Danisman.DSoyadi
                }).ToList();
            }

            return Ogrenciler;
        }
    }
}

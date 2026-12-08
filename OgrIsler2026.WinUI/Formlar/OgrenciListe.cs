using OgrIsler2026.WinUI.Model;
using OgrIsler2026.WinUI.Model.ViewModel;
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
    public partial class OgrenciListe : Form
    {
        public OgrenciListe()
        {
            InitializeComponent();
        }

        private void OgrenciListe_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = OgrenciListesi();
            label2.Text = dataGridView1.Rows.Count.ToString();

        }

        List<OgrenciListeViewModel> OgrenciListesi()
        {
            List<OgrenciListeViewModel> ogrenciler = new List<OgrenciListeViewModel>();
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                ogrenciler=db.OkulBilgileri.Select(x=> new OgrenciListeViewModel()
                {
                    OgrNo = x.OgrNo,
                    AdiSoyadi = x.KisiselBilgi.Adi + " " + x.KisiselBilgi.Soyadi,
                    BolumAdi = x.Program.Bolum.BAdi,
                    ProgramAdi = x.Program.PAdi,
                    Sinif = x.Sinif,
                    DanismanAdiSoyadi = x.Danisman.DAdi + " " + x.Danisman.DSoyadi
                }).ToList();
            }
            return ogrenciler;  
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OgrenciListeViewModel ogrenci = OgrenciListesi().Where(x => x.OgrNo == maskedTextBox1.Text).FirstOrDefault();
            if (ogrenci == null)
            {
                MessageBox.Show("Girilen Öğrenci Numarası ile eşleşen öğrenci bulunamadı.");
                return;
            }
            else
            {
                dataGridView1.DataSource = new List<OgrenciListeViewModel>() { ogrenci };
                dataGridView1.Refresh();
            }

           

        }
    }
}

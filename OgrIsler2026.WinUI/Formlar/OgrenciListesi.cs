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
            comboBox1.DisplayMember = "BAdi";
            comboBox1.ValueMember = "BKodu";
            comboBox1.DataSource = BolumListe();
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

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string OgrAdi = maskedTextBox2.Text;
            string OgrSoyadi = maskedTextBox3.Text;

            if ((!string.IsNullOrEmpty(OgrAdi)) && (!string.IsNullOrEmpty(OgrSoyadi)))
            {
                dataGridView1.DataSource = KayitliOgrenciler().Where(x => x.Adi.Contains(OgrAdi)).Where(x=>x.Soyadi.Contains(OgrSoyadi)).ToList();
            }
            else if(!string.IsNullOrEmpty(OgrAdi))
            {
                dataGridView1.DataSource = KayitliOgrenciler().Where(x => x.Adi.Contains(OgrAdi)).ToList();
            }
            else if (!string.IsNullOrEmpty(OgrSoyadi))
            {
                dataGridView1.DataSource = KayitliOgrenciler().Where(x => x.Soyadi.Contains(OgrSoyadi)).ToList();
            }
            else
            {
                dataGridView1.DataSource = KayitliOgrenciler();
            }
        }

        List<Bolum> BolumListe()
        {
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                return db.Bolumler.ToList();
            }
        }

        List<ProGRAM> ProgramListe(string BolumKodu)
        {
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                return db.Programlar.Where(x => x.BKodu == BolumKodu).ToList();
            }
        }

        List<DanismanViewModel> DanismanListe(string BolumKodu)
        {
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                return db.Danismanlar.Where(x => x.BKodu == BolumKodu).Select(x => new DanismanViewModel()
                {
                    DanismanKodu = x.DKodu,
                    DAdiSoyadi = x.DAdi + " " + x.DSoyadi
                }).ToList();
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            comboBox2.DisplayMember = "PAdi";
            comboBox2.ValueMember = "PKodu";
            comboBox2.DataSource = ProgramListe(comboBox1.SelectedValue.ToString());

            listBox1.DisplayMember = "DAdiSoyadi";
            listBox1.ValueMember = "DanismanKodu";
            listBox1.DataSource = DanismanListe(comboBox1.SelectedValue.ToString());
            //MessageBox.Show(comboBox1.SelectedValue.ToString());
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = KayitliOgrenciler().Where(x => x.ProgramKodu == comboBox2.SelectedValue.ToString()).ToList();
            label2.Text =dataGridView1.Rows.Count.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = KayitliOgrenciler().Where(x => x.DanismanKodu == (int)listBox1.SelectedValue).ToList();
            label2.Text = dataGridView1.Rows.Count.ToString();
        }
    }
}

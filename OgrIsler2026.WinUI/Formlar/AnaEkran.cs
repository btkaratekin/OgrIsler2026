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
    public partial class AnaEkran : Form
    {
        public AnaEkran()
        {
            InitializeComponent();
        }

        private void AnaEkran_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void programHakkındaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hakkinda hakkinda = new Hakkinda();
            hakkinda.ShowDialog();
        }

        private void sistemeKayıtlıÖğrencilerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OgrenciListesi ogrliste = new OgrenciListesi();
            ogrliste.MdiParent = this;
            ogrliste.WindowState= FormWindowState.Maximized;
            ogrliste.Show();
        }
    }
}

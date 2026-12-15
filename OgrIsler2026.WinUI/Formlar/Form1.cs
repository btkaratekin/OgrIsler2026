using OgrIsler2026.WinUI.Model;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (OgrIsler2026Entities db = new OgrIsler2026Entities())
            {
                var bilgiler = db.KisiselBilgiler.Select(x => new
                {

                    OgrNo = x.OgrNo,
                    Adi = x.Adi,
                    Soyadi = x.Soyadi,
                    tckimlik = x.TcKimlik,
                    dogumtarihi = x.DTarih

                }).ToList();
                dataGridView1.DataSource = bilgiler;
            }

        }
    }
}

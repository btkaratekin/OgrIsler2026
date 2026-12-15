using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OgrIsler2026.WinUI.Model.ViewModel
{
    internal class OgrenciListeViewModel
    {
        public string OgrNo { get; set; }

        public string Adi {  get; set; }
        public string Soyadi  { get; set; }
        public string AdiSoyadi { get; set; }
        public string BolumAdi { get; set; }
        public string ProgramKodu { get; set; }
        public string ProgramAdi { get; set; }

        public int Sinif { get; set; }

        public int? DanismanKodu { get; set; }
        public string DanismanAdiSoyadi { get; set; }

    }
}

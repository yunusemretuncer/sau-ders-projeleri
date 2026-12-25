using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_Proje
{
    internal  abstract class Oturan
    {
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string TC { get; set; }
        public int DaireId { get; set; }

        public bool BorcuVarMi { get; set; }
    }
}

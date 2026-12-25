using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_Proje
{
    internal class Daire : Mekan
    {
        public int BinaNo { get; set; }
        public int DaireNo { get; set; }
        public bool BorcuVarMi { get; set; }
        public void BorcVarMi_Set(bool yeniDurum)
        {
            this.BorcuVarMi = yeniDurum;
        }

    }

    
}

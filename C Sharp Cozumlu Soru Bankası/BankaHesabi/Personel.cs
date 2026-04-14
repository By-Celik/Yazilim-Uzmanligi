using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankaHesabi
{
    public class Personel
    {
        private string ad;
        private decimal maas;
        private string departman;
        private bool aktif;
        private DateTime acilisTarihi;

        public string Ad
        {
            get { return ad; }
            set { ad = value; }
        }
        public decimal Maas 
            {
            get { return maas; }
            set { maas = value; }
        }
        public string Departman
        {
            get { return departman; }
            set { departman = value; }
        }
        public bool Aktif
        {
            get { return aktif; }
            set { aktif = value; }
        }
        public DateTime AcilisTarihi
        {
            get { return acilisTarihi; }
            set { acilisTarihi = value; }
        }



    }
}

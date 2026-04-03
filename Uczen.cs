using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace DataBindingZadanie
{
    public class Uczen
    {
        public string Klasa { get; set; }
        public string Imie { get; set; }
        public string Nazwisko { get; set; }
        public long Pesel { get; set; }
        public string AdresZ { get; set; }
        public int nrT { get; set; }
        public string AdresM { get; set; }
        public List<int> ListaOcen { get; set; }
        public Uczen(string k, string i, string na, long p, string aZ, int nr, string aM, List<int> lO)
        {
            Klasa = k;
            Imie = i;
            Nazwisko = na;
            Pesel = p;
            AdresZ = aZ;
            nrT = nr;
            AdresM = aM;
            ListaOcen = lO;
        }
    }
}

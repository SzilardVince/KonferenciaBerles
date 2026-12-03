using System;
using System.Collections.Generic;
using System.Text;

namespace KonferenciaBerles
{
    public class Teremberles
    {
        public string CegNev { get; set; }  
        public string TeremTipus { get; set; }
        public int BereltOrak { get; set; }
        public int ResztvevokSzama { get; set; }
        public bool KaveSzunet { get; set; }
        public Teremberles(string sor)
        {
            string[] mezok = sor.Split(';');
            CegNev = mezok[0];
            TeremTipus = mezok[1];
            BereltOrak = int.Parse(mezok[2]);
            ResztvevokSzama = int.Parse(mezok[3]);
            KaveSzunet = bool.Parse(mezok[4]);
        }
public int FizetendoOsszeg()
        {
            int fizetendo=0;
            if(TeremTipus== "KISTEREM")
            {
                fizetendo += BereltOrak * 12000;
            }
            else
            {
                fizetendo += BereltOrak * 25000;
            }
            if (KaveSzunet)
            {
                fizetendo += ResztvevokSzama * 1800;
            }
            if (BereltOrak >= 6)
            {
                fizetendo = int.Parse((((double)fizetendo)*0.9).ToString());
            }
            return fizetendo;
        }
        public override string ToString()
        {
            string szunet="";
            if (KaveSzunet)
            {
                szunet = "Kávészünettel";
            }
            else
            {
                szunet = "Kávészünet nélkül";
            }
            return $"{CegNev} ({TeremTipus}): {BereltOrak} óra, {ResztvevokSzama} fő [{szunet}] - Fizetendő: {FizetendoOsszeg()} Ft";
        }

    }
}


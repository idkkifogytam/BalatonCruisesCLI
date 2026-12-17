using System;
using System.Collections.Generic;
using System.Text;

namespace BalatonCruisesCLI
{
    internal class Hajozas
    {
        public DateTime Datum { get; set; }
        public string Jarat { get; set; }
        public string Kikoto { get; set; }

        public double Tav_km { get; set; }
        public int Ido_perc { get; set; }
        public int Utasok { get; set; }
        public string Kapitany { get; set; }


        public override string ToString() =>
        
            $"\tDatum: {Datum}\n" +
            $"\tJarat: {Jarat}\n" +
            $"\tKikoto: {Kikoto}\n" +
            $"\tTav_km: {Tav_km}\n" +
            $"\tIdo_perc: {Ido_perc}\n" +
            $"\tUtasok: {Utasok}\n" +
            $"\tKapitany: {Kapitany}\n";

        public Hajozas(string sor)
        {
            var data = sor.Split(';');
            Datum = DateTime.Parse(data[0]);
            Jarat = data[1];
            Kikoto = data[2];
            Tav_km = double.Parse(data[3]);
            Ido_perc = int.Parse(data[4]);
            Utasok = int.Parse(data[5]);
            Kapitany = data[6];
        } 
        
    }
}

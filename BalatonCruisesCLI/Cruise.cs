using System;
using System.Collections.Generic;
using System.Text;

namespace BalatonCruisesCLI
{
    internal class Cruise
    {

            public DateTime Datum { get; set; }
            public string Jarat { get; set; }
            public string Kikoto { get; set; }

            public float Tav_km { get; set; }
            public int Ido_perc { get; set; }
            public int Utasok { get; set; }
            public string Kapitany { get; set; }


            public override string ToString() =>

                $"\tDatum:           {Datum}\n" +
                $"\tJarat:         {Jarat}\n" +
                $"\tKikoto:         {Kikoto}\n" +
                $"\tTav_km:    {Tav_km}\n" +
                $"\tIdo_perc:    {Ido_perc}\n" +
                $"\tUtasok:     {Utasok}\n" +
                $"\tKapitany:         {Kapitany}\n";

            public Cruise(string row)
            {
                var data = row.Split(';');
                Datum = Convert.ToDateTime(data[0]);
                Jarat = data[1];
                Kikoto = data[2];
                Tav_km = float.Parse(data[3].Replace('.', ','));
                Ido_perc = int.Parse(data[4]);
                Utasok = int.Parse(data[5]);
                Kapitany = data[6];
            }

        }
    }


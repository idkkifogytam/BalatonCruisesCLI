using BalatonCruisesCLI;
using System.Text;


List<Cruise> Cruises = [];

const string FilePath = "..\\..\\..\\data\\cruises.csv";

StreamReader sr = new StreamReader(FilePath, Encoding.UTF8);
sr.ReadLine(); 

while (!sr.EndOfStream)
{
    Cruises.Add(new Cruise(sr.ReadLine()));
}

var f01 = Cruises.Count;
Console.WriteLine($"1. feladat:Járatok száma: {f01}");

var f02 = Cruises.Sum(c=> c.Utasok);
Console.WriteLine($"2. feladat: Összes utas: {f02}");

var f03 = Cruises.Max(c => c.Utasok);
Console.WriteLine($"3. feladat: A legtöbb utast szállító járat: {f03}");
foreach (var cruise in Cruises)
{
    if (cruise.Utasok == f03)
    {
        Console.WriteLine($"\t{cruise.Jarat} ({cruise.Kikoto}), {cruise.Datum.ToString("yyyy.MM.dd.")}, {cruise.Tav_km}, {cruise.Ido_perc}, {cruise.Utasok} utas, kapitány: {cruise.Kapitany}");
    }
}

var f04 = Math.Round(Cruises.Average(c => c.Tav_km),2);
Console.WriteLine($"4. feladat: Az átlagos táv: {f04} km");

var f05 = Cruises.Any(c => c.Ido_perc > 180);
Console.WriteLine($"5. feladat: {(f05 ? "Volt" : "Nem volt olyan")}, járat, amely 180 percnél tovább tartott.");

var f06 = Cruises.Where(c => c.Tav_km >= 30).OrderByDescending(c => c.Tav_km);
Console.Write($"6. feladat: A legalább 30 km-es járatok: ");
foreach (var cruise in f06)
{
    Console.Write($"\n\t{cruise.Jarat} : {cruise.Tav_km} km");
}

var f07 = Cruises.GroupBy(c => c.Kikoto).OrderByDescending(c => c.Count());
Console.Write($"\n7. feladat: Kikötőnként a járatok száma: ");
foreach (var cruise in f07)
{
    Console.Write($"\n\t {cruise.Key} : {cruise.Count()}  db");
}
var f08 = Cruises.GroupBy(c => c.Kikoto).OrderByDescending(c => c.Sum(x => x.Utasok));
Console.Write($"\n8.feladat: Kikötőnként az utasok száma:");
foreach (var cruise in f08)
{
    Console.Write($"\n\t {cruise.Key} : {cruise.Sum(c => c.Utasok)}  fő");
}

var f09 = Cruises.GroupBy(c => c.Kapitany);

Console.Write("\n$9. feladat: Kapitányonként a leghosszabb járat: ");
foreach (var cruise in f09)
{
    Console.Write($"\n\t {cruise.Key}: ({cruise.Max(c => c.Tav_km)}) ");
}
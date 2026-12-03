using KonferenciaBerles;
List<Teremberles> berlesek = new List<Teremberles>();
Console.WriteLine("Rögzített terembérlések:");
string[] sorok = File.ReadAllLines("berlesek.txt");
foreach(string sor in sorok)
{
    berlesek.Add(new Teremberles(sor));
    Console.WriteLine(new Teremberles(sor).ToString());
}
Console.WriteLine($"\nÖsszesített statisztika:");
Console.WriteLine($"Konferenciaközpont teljes bevétele: {berlesek.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb bérlés: {berlesek.Min(x=>x.BereltOrak)} óra, leghosszabb bérlés: {berlesek.Max(x=>x.BereltOrak)} óra");
Console.WriteLine($"Átlagos résztvevői létszám: {berlesek.Average(x=>x.ResztvevokSzama):F1} fő");
Console.WriteLine($"Legtöbbet fizető cég: {berlesek.MaxBy(x=>x.FizetendoOsszeg()).CegNev} ({berlesek.MaxBy(x=>x.FizetendoOsszeg()).FizetendoOsszeg()} FT)");
Console.WriteLine($"Kávészünetes bérlések száma: {berlesek.Count(x=>x.KaveSzunet==true)} db");
Console.WriteLine($"\nNAGYTEREM bérlések:");

foreach(Teremberles aktualis in berlesek.FindAll(x=>x.TeremTipus== "NAGYTEREM"))
{
    Console.WriteLine($"{aktualis.CegNev} ({aktualis.ResztvevokSzama} fő)");

}
Console.WriteLine($"\nEldöntés:");
Console.WriteLine($"Volt 300 000 Ft feletti bérlés: {(berlesek.Max(x=>x.FizetendoOsszeg() > 300000) ? "Igen" : "Nem")}");
Console.WriteLine($"\nTop 3 legnagyobb létszámú rendezvény:");
int ciklus = 0;
foreach (Teremberles aktualis in berlesek.OrderByDescending(x => x.ResztvevokSzama).Take(3))
{
    ciklus++;
    Console.WriteLine($"{ciklus}. {aktualis.CegNev} - {aktualis.ResztvevokSzama} fő");
}
using KonferenciaBerles;
List<Teremberles> berlesek = new List<Teremberles>(); 
string[] sorok = File.ReadAllLines("berlesek.txt");
foreach(string sor in sorok)
{
    berlesek.Add(new Teremberles(sor));
    Console.WriteLine(new Teremberles(sor).ToString());
}
using System;
using System.IO;
class Mieszkanie
{
    public string Miasto;
    public string Ulica;
    public double Metraz;
    public int LiczbaPokoi;
    public int Pietro;
    public double Cena;
    public bool CzyBalkon;

    public Mieszkanie(string miasto, string ulica, double metraz, int liczbaPokoi, int pietro, double cena, bool czyBalkon)
    {
        Miasto = miasto;
        Ulica = ulica;
        Metraz = metraz;
        LiczbaPokoi = liczbaPokoi;
        Pietro = pietro;
        Cena = cena;
        CzyBalkon = czyBalkon;
    }
    public string Opis()
    {
        string balkon = CzyBalkon ? "Tak" : "Nie";

        return "--- OGŁOSZENIE MIESZKANIA ---\n" +
               "Lokalizacja: " + Miasto + ", ul. " + Ulica + "\n" +
               "Metraż: " + Metraz + " m2\n" +
               "Liczba pokoi: " + LiczbaPokoi + "\n" +
               "Piętro: " + Pietro + "\n" +
               "Balkon: " + balkon + "\n" +
               "Cena: " + Cena + " zł\n";
    }
}

class Program
{
    static void Main()
    {
        Mieszkanie mieszkanie = new Mieszkanie("Gdańsk", "Grunwaldzka", 50.09, 3, 27, 3400000, false);

        string opis = mieszkanie.Opis();

        string plik = "mieszkanie.txt";
        File.WriteAllText(plik, opis);

        string kolejnyplik = File.ReadAllText(plik);
        Console.WriteLine(kolejnyplik);
    }
}
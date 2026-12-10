using System;
using System.IO;
using System.Text.Json;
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



class Pracownik
{
    public string Imie;
    public string Nazwisko;
    public int Wiek;
    public string Zawod;
    public string Wyksztalcenie;
    public string Adres;
    public bool CzyAwans;

    public Pracownik(string imie, string nazwisko, int wiek, string zawod, string wyksztalcenie, string adres, bool czyAwans)
    {
        Imie = imie;
        Nazwisko = nazwisko;
        Wiek = wiek;
        Zawod = zawod;
        Wyksztalcenie = wyksztalcenie;
        Adres = adres;
        CzyAwans = czyAwans;
    }
    public string Opis()
    {
        string awans = CzyAwans ? "Tak" : "Nie";

        return "--- KARTA PRACOWNIKA ---\n" +
               "Imię i nazwisko: " + Imie + " " + Nazwisko + "\n" +
               "Wiek: " + Wiek + "\n" +
               "Zawód: " + Zawod + "\n" +
               "Wyksztalcenie: " + Wyksztalcenie + "\n" +
               "Adres: " + Adres + "\n" +
               "Awans: " + awans;
    }
}

class Pracownicy
{
    static void Main()
    {
        Pracownik pracownik1 = new("Bogdan", "Bogdanowicz", 36, "Elektryk", "Średnie", "Gdańsk, ul. Grunwaldzka", false);
        Pracownik pracownik2 = new("Mariusz", "Mariuszowicz", 44, "Tokarz", "Średnie", "Warszawa, ul. Elektryczna", false);
        Pracownik pracownik3 = new("Marek", "Markowski", 57, "Hydraulik", "Wyższe", "Wrocław, ul. Niska", false);
        Pracownik pracownik4 = new("Janusz", "Jankowski", 51, "Mechanik", "Średnie", "Szczecin, ul. Srebrna", true);
        List<Pracownik> pracownicy = [pracownik1, pracownik2, pracownik3, pracownik4];
        pracownicy.Add(pracownik1);

        Console.WriteLine(pracownicy[0].Wyksztalcenie);

        string json_lista = JsonSerializer.Serialize(pracownicy);
        File.WriteAllText("pracownicy.json", json_lista);
        Console.WriteLine("Serializacja zakończona");

        string json_fromlista = File.ReadAllText("pracownicy.json");
        List<Pracownik> zapisani_pracownicy = JsonSerializer.Deserialize<List<Pracownik>>(json_fromlista);
        Console.WriteLine("Deserializacja zakończona.");
    }
}

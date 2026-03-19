namespace Wypozyczalnia;

public abstract class Sprzet
{
    private static int liczbaId = 0;
    public int Id { get; private set; }
    public string Nazwa { get; set; }
    public bool CzyDostepny { get; set; }

    public Sprzet()
    {
        liczbaId++;
        Id = liczbaId;
    }

    protected Sprzet(string nazwa)
    {
        Id = liczbaId;
        Nazwa = nazwa;
        CzyDostepny = true;
    }

    public virtual string Opis()
    {
        string dostepnosc = CzyDostepny ? "Dostępny" : "Niedostępny";
        return Id + " " + Nazwa + " " + dostepnosc;
    }
}
namespace Wypozyczalnia;

public abstract class Sprzet
{
    private static int liczbaId = 0;
    public int Id { get; private set; }
    public string Nazwa { get; set; }
    
    public bool CzyDostepny { get; set; }
    
    protected Sprzet(string nazwa)
    {
        liczbaId++;
        Id = liczbaId;
        Nazwa = nazwa;
        CzyDostepny = true;
    }

    public virtual string Opis()
    {
        string dostepnosc = CzyDostepny ? "Dostępny" : "Niedostępny";
        return $"ID: {Id} | Nazwa: {Nazwa} | Dostępność: {dostepnosc} | ";
    }
}

public class Laptop : Sprzet
{
    public string Procesor { get; set; }
    public int PojemnoscDysku { get; set; }
    public int Przekatna { get; set; }

    public Laptop(string nazwa, string procesor, int pojemnoscDysku, int przekatna) : base(nazwa)
    {
        PojemnoscDysku = pojemnoscDysku;
        Procesor = procesor;
        Przekatna = przekatna;
    }

    public override string Opis()
    {
        return base.Opis() + $" Pojemnosc dysku: {PojemnoscDysku} | Procesor: {Procesor} | Przekatna: {Przekatna}";
    }
}

public class Mikrofon : Sprzet
{
    public int Bateria { get; set; }
    public int Dlugosc { get; set; }

    public Mikrofon(string nazwa, int bateria, int dlugosc ) : base(nazwa)
    {
        Bateria = bateria;
        Dlugosc = dlugosc;
    }

    public override string Opis()
    {
        return base.Opis() + $" Pojemność baterii: {Bateria} mAh | Długość: {Dlugosc}";
    }
}

public class Kamera : Sprzet
{
    public string Obiektyw { get; set; }
    public string Rozdzielczosc { get; set; }

    public Kamera(string nazwa, string obiektyw, string rozdzielczosc) : base(nazwa)
    {
        Obiektyw = obiektyw;
        Rozdzielczosc = rozdzielczosc;
    }

    public override string Opis()
    {
        return base.Opis() + $"Obiektyw: {Obiektyw} | Rozdzielczosc: {Rozdzielczosc}";
    }
}
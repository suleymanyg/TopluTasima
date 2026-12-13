namespace Soru1_TopluTasima;

// Arayüzden nesne oluşturulamaz; yalnızca Otobus veya Metro üretilir.
public interface ITasimaAraci
{
    int Kapasite { get; }
    int GuzergahNo { get; }
    int YolcuSayisi { get; }
    decimal Hasilat { get; }
    bool YolcuAl();
    string UcretTahsilEt();
}

public class Otobus : ITasimaAraci
{
    public int Kapasite { get; }
    public int GuzergahNo { get; }
    public int YolcuSayisi { get; private set; }
    public decimal Hasilat { get; private set; }

    public Otobus(int guzergahNo, int kapasite)
    {
        GuzergahNo = guzergahNo;
        Kapasite = kapasite;
    }

    public bool YolcuAl()
    {
        if (YolcuSayisi >= Kapasite) return false;
        YolcuSayisi++;
        return true;
    }

    public string UcretTahsilEt()
    {
        Hasilat += 20;
        return "Otobüs: Kart okutuldu, 20 TL tahsil edildi.";
    }

    public override string ToString() => $"Otobüs - Hat {GuzergahNo}";
}

public class Metro : ITasimaAraci
{
    public int Kapasite { get; }
    public int GuzergahNo { get; }
    public int YolcuSayisi { get; private set; }
    public decimal Hasilat { get; private set; }

    public Metro(int guzergahNo, int kapasite)
    {
        GuzergahNo = guzergahNo;
        Kapasite = kapasite;
    }

    public bool YolcuAl()
    {
        if (YolcuSayisi >= Kapasite) return false;
        YolcuSayisi++;
        return true;
    }

    public string UcretTahsilEt()
    {
        Hasilat += 15;
        return "Metro: Turnikeden geçildi, 15 TL tahsil edildi.";
    }

    public override string ToString() => $"Metro - Hat {GuzergahNo}";
}

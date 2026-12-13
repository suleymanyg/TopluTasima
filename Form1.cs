namespace Soru1_TopluTasima;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();

        // Farklı sınıflar aynı arayüz tipiyle tutulur.
        cmbArac.Items.Add(new Otobus(34, 5));
        cmbArac.Items.Add(new Metro(2, 8));
        cmbArac.SelectedIndex = 0;
    }

    void cmbArac_SelectedIndexChanged(object sender, EventArgs e) => Guncelle();

    ITasimaAraci Secili => (ITasimaAraci)cmbArac.SelectedItem;

    void YolcuTikla(object sender, EventArgs e)
    {
        string mesaj = Secili.YolcuAl() ? Secili.UcretTahsilEt() : "Araç dolu, yolcu alınamadı!";
        lstIslem.Items.Insert(0, mesaj);
        Guncelle();
    }

    void Guncelle()
    {
        lblBilgi.Text = $"Güzergah No: {Secili.GuzergahNo}\nKapasite: {Secili.Kapasite}\n" +
                        $"Yolcu Sayısı: {Secili.YolcuSayisi}\nHasılat: {Secili.Hasilat} TL";
    }
}

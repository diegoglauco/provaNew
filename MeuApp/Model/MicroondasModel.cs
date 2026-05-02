namespace MeuApp;

public class MicroondasModel
{
    public string Tempo { get; set; }
    public string Potencia { get; set; }

    public MicroondasModel()
    {
        Tempo = "00:00:00";
        Potencia = "0";
    }
}
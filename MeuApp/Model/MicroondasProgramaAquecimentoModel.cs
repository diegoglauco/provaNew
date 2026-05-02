namespace MeuApp;

public class MicroondasProgramaAquecimentoModel
{
    public string Nome { get; set; }
    public string Tempo { get; set; }
    public string Potencia { get; set; }

    public MicroondasProgramaAquecimentoModel()
    {
        Nome = "";
        Tempo = "00:00:00";
        Potencia = "0";
    }

    public MicroondasProgramaAquecimentoModel(string nome, string tempo, string potencia)
    {
        Nome = nome;
        Tempo = tempo;
        Potencia = potencia;
    }
}
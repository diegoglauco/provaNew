namespace MeuApp;

public class MicroondasController
{
    private MicroondasModel model;

    public MicroondasController(MicroondasModel model)
    {
        this.model = model;
    }
    public static string NormalizarTempo(string tempo)
    {
        if (string.IsNullOrWhiteSpace(tempo))
            return "00:00:00";

        string[] partes = tempo.Split(':');

        Array.Resize(ref partes, 3);

        for (int i = 0; i < partes.Length; i++)
        {
            int valor;

            if (!int.TryParse(partes[i], out valor))
                valor = 0;

            if (valor > 59)
                valor = 59;

            if (valor < 0)
                valor = 0;

            partes[i] = valor.ToString("D2");
        }

        return string.Join(":", partes);
    }
    public void InserirNumero(Control campo, string valor)
    {
        if (campo is MaskedTextBox mtxt)
        {
            mtxt.Focus();
            mtxt.SelectedText = valor;
        }
        else if (campo is TextBox txt)
        {
            txt.Text += valor;
            txt.SelectionStart = txt.Text.Length;
        }
    }
    public string Iniciar(MicroondasModel model)
    {
        //string tempo, string potencia
        return $"Tempo: {model.Tempo}, Potência: {model.Potencia}";
    }

    public string AtualizarProcesso(string progressoAtual, int potencia, int limiteCaracteres)
    {
        if (potencia <= 0)
            potencia = 1;

        string novo = progressoAtual + new string('.', potencia) + " ";

        if (novo.Length > limiteCaracteres)
        {
            return new string('.', potencia) + " ";
        }

        return novo;
    }
    public string TextoFinal()
    {
        return "Aquecimento Concluído";
    }


}

using MeuApp;

namespace MeuApp;

public partial class Form1 : Form
{
    private bool pausado = false;
    private MicroondasModel model;
    private MicroondasProgramaAquecimentoModel modelPrograma;
    private MicroondasController controller;

    private bool _atualizando = false;
    #region onload
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        model = new MicroondasModel();
        modelPrograma = new MicroondasProgramaAquecimentoModel();
        controller = new MicroondasController(model);


        txtTempo.Enter += (s, ev) => campoAtivo = txtTempo;
        txtPotencia.Enter += (s, ev) => campoAtivo = txtPotencia;
        lblProcesso.Visible = false;
    }
    #endregion

    private void TocarBeep()
    {
        Console.Beep(800, 80); // frequência, duração (ms)
    }
    private TimeSpan tempoRestante = TimeSpan.Zero;
    private bool emExecucao = false;
    private System.Windows.Forms.Timer Timer1;
    private string progresso = "";

    private bool piscando = false;
    private int contadorBlink = 0;
    private bool visivel = true;
    private bool executarProgramaclick = false;

    private EstadoMicroondas estado = EstadoMicroondas.Parado;

    private void ExecutarPrograma(string nome)
    {
        executarProgramaclick = true;
        btnIniciar.Enabled = false;
        List<(string Nome, string Tempo, string Potencia)> programas =
            new List<(string, string, string)>
        {
        ("Pipoca", "00:03:00", "7"),
        ("Leite", "00:05:00", "5"),
        ("Carnes de Boi", "00:14:00", "4"),
        ("Frango", "00:08:00", "7"),
        ("Feijão", "00:08:00", "9")
        };

        var programa = programas.FirstOrDefault(p =>
            string.Equals(p.Nome.Trim(), nome.Trim(), StringComparison.OrdinalIgnoreCase));

        if (string.IsNullOrEmpty(programa.Nome))
        {
            MessageBox.Show("Programa não encontrado: " + nome);
            return;
        }

        txtTempo.Text = programa.Tempo;
        txtPotencia.Text = programa.Potencia;

        tempoRestante = TimeSpan.Parse(programa.Tempo);

        progresso = "";
        emExecucao = true;

        lblProcesso.Visible = true;
        lblProcesso.Text = "";
        Timer1.Start();

    }



    private void Timer1_Tick(object? sender, EventArgs e)
    {
        // 🔥 1. PISCAR (FINALIZAÇÃO)
        if (piscando)
        {
            visivel = !visivel;

            lblProcesso.Visible = true; // 🔥 GARANTE VISIBILIDADE SEMPRE
            lblProcesso.Text = visivel ? controller.TextoFinal() : "";

            contadorBlink++;

            if (contadorBlink >= 10)
            {
                piscando = false;
                contadorBlink = 0;

                lblProcesso.Text = "";
                lblProcesso.Visible = false;

                txtPotencia.Clear();
                txtPotencia.Text = "";

                txtTempo.Clear();
                txtTempo.Mask = "00:00:00";
                txtTempo.SelectionStart = 0;

                progresso = "";
                emExecucao = false;

                Timer1.Stop();
            }

            return;
        }

        // 🔥 2. EXECUÇÃO NORMAL
        if (emExecucao && tempoRestante.TotalSeconds > 0)
        {
            lblProcesso.Visible = true; // 🔥 IMPORTANTE SEMPRE REATIVAR

            tempoRestante = tempoRestante.Add(TimeSpan.FromSeconds(-1));
            txtTempo.Text = tempoRestante.ToString(@"hh\:mm\:ss");

            if (!int.TryParse(txtPotencia.Text, out int potencia))
                potencia = 1;

            progresso = controller.AtualizarProcesso(
                progresso,
                potencia,
                lblProcesso.Width / 8
            );

            lblProcesso.Text = progresso;

            return;
        }

        // 🔥 3. FINAL DO TEMPO → INICIA PISCAR
        if (emExecucao && tempoRestante.TotalSeconds <= 0)
        {
            lblProcesso.Visible = true; // 🔥 GARANTE QUE NÃO SUMA

            lblProcesso.Text = controller.TextoFinal();
            TocarBeep();
            TocarBeep();
            TocarBeep();
            piscando = true;
            contadorBlink = 0;
            visivel = true;
            Timer1.Start();

        }
    }
    private void BtnIniciar_Click(object sender, EventArgs e)
    {
        TocarBeep();


        Console.WriteLine(estado);
        piscando = false;
        contadorBlink = 0;
        visivel = true;

        lblProcesso.Visible = true;

        if (string.IsNullOrWhiteSpace(txtPotencia.Text))
            txtPotencia.Text = "10";

        model.Potencia = txtPotencia.Text;

        // 🔥 tenta ler tempo atual do textbox
        TimeSpan tempoAtual;

        if (!TimeSpan.TryParse(txtTempo.Text, out tempoAtual))
            tempoAtual = TimeSpan.Zero;

        // 🔥 REGRA PRINCIPAL
        if (emExecucao && tempoRestante > TimeSpan.Zero && !executarProgramaclick)
        {
            // já rodando → soma 30 segundos
            tempoRestante = tempoRestante.Add(TimeSpan.FromSeconds(30));
        }
        else
        {
            // primeira execução ou reset
            tempoRestante = (tempoAtual == TimeSpan.Zero)
                ? TimeSpan.FromSeconds(30)
                : tempoAtual;
        }

        txtTempo.Text = tempoRestante.ToString(@"hh\:mm\:ss");

        progresso = "";

        emExecucao = true;
        estado = EstadoMicroondas.Rodando;
        Timer1.Start();
        estado = EstadoMicroondas.Finalizando;

    }
    private void BtnParar_Click(object sender, EventArgs e)
    {
        TocarBeep();
        if (!btnIniciar.Enabled)
        {
            btnIniciar.Enabled = true;
        }


        if (!pausado && emExecucao)
        {
            // Primeiro clique → pausa
            Timer1.Stop();
            pausado = true;
            emExecucao = false;
            estado = EstadoMicroondas.Pausado;
        }
        else if (pausado && !emExecucao)
        {
            // Segundo clique → limpa tudo
            Timer1.Stop();
            txtTempo.Clear();
            txtTempo.Mask = "00:00:00";
            txtTempo.SelectionStart = 0;
            txtPotencia.Text = "";
            pausado = false;
            emExecucao = false;
            lblProcesso.Text = "";
            lblProcesso.Visible = false;
            estado = EstadoMicroondas.Parado;
        }
        else
        {
            // Primeiro clique → pausa
            Timer1.Stop();
            pausado = true;
            emExecucao = false;
            estado = EstadoMicroondas.Pausado;
        }
    }

    private void BtnPipoca_Click(object sender, EventArgs e)
    {
        TocarBeep();
        Console.WriteLine(estado);
        piscando = false;
        contadorBlink = 0;
        visivel = true;

        lblProcesso.Visible = true;

        if (string.IsNullOrWhiteSpace(txtPotencia.Text))
            txtPotencia.Text = "7";

        model.Potencia = txtPotencia.Text;

        // 🔥 tenta ler tempo atual do textbox
        TimeSpan tempoAtual;

        if (!TimeSpan.TryParse(txtTempo.Text, out tempoAtual))
            tempoAtual = TimeSpan.Zero;

        txtTempo.Text = TimeSpan.FromMinutes(3).ToString(@"hh\:mm\:ss");

        progresso = "";

        emExecucao = true;
        estado = EstadoMicroondas.Rodando;
        Timer1.Start();
        estado = EstadoMicroondas.Finalizando;
    }

    private void Numero_Click(object sender, EventArgs e)
    {
        TocarBeep();
        Button btn = (Button)sender;

        if (controller != null)
        {
            if (campoAtivo is TextBoxBase tb)
            {
                controller.InserirNumero(tb, btn.Text);
            }
        }

    }

    // Limita a potência a 10000 e impede caracteres não numéricos
    private void TxtPotencia_TextChanged(object sender, EventArgs e)
    {
        if (int.TryParse(txtPotencia.Text, out int valor))
        {
            if (valor > 10000)
            {
                txtPotencia.Text = "10000";
                txtPotencia.SelectionStart = txtPotencia.Text.Length; // mantém cursor no fim
            }
        }
    }
    private void TxtPotencia_KeyPress(object sender, KeyPressEventArgs e)
    {
        if (e.KeyChar == (char)8) return; // backspace

        if (!char.IsDigit(e.KeyChar))
            e.Handled = true;
    }

    // Normaliza o tempo para o formato HH:MM:SS e também ajusta o valor maior que 59
    private void TxtTempo_TextChanged(object sender, EventArgs e)
    {
        if (_atualizando)
            return;

        if (sender is not MaskedTextBox mtb)
            return;

        if (!mtb.MaskCompleted)
            return;

        _atualizando = true;

        mtb.Text = MicroondasController.NormalizarTempo(mtb.Text);
        mtb.SelectionStart = mtb.Text.Length;

        _atualizando = false;
    }

    public Form1()
    {
        InitializeComponent();
        model = new MicroondasModel();
        controller = new MicroondasController(model);

        Timer1 = new System.Windows.Forms.Timer();
        Timer1.Interval = 1000;
        Timer1.Tick += Timer1_Tick;

    }
}

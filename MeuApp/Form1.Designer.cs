
using System.Drawing.Drawing2D;
namespace MeuApp;

partial class Form1
{
    private TextBox txtPotencia;
    private MaskedTextBox txtTempo;
    private Control campoAtivo;
    //private TextBox campoAtivo;
    private Button btnIniciar;
    private Button[] botoesNumericos;

    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblProcesso;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>

    private void InitializeComponent()
    {
        this.ClientSize = new Size(400, 650);
        this.Text = "Micro Ondas";
        this.BackColor = Color.FromArgb(30, 30, 30);

        #region LABEL TEMPO
        Label lblTempo = new Label();
        lblTempo.Text = "TEMPO:";
        lblTempo.Location = new Point(50, 10);
        lblTempo.AutoSize = true;
        lblTempo.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblTempo.ForeColor = Color.Lime;
        this.Controls.Add(lblTempo);
        #endregion

        #region LABEL POTENCIA
        Label lblPotencia = new Label();
        lblPotencia.Text = "POTÊNCIA:";
        lblPotencia.Location = new Point(200, 10);
        lblPotencia.AutoSize = true;
        lblPotencia.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        lblPotencia.ForeColor = Color.Lime;
        this.Controls.Add(lblPotencia);
        #endregion

        txtTempo = new MaskedTextBox();
        txtTempo.Location = new Point(50, 30);
        txtTempo.Width = 120;
        txtTempo.Mask = "00:00:00";
        txtTempo.TextAlign = HorizontalAlignment.Center;
        txtTempo.Font = new Font("Consolas", 14, FontStyle.Bold);
        txtTempo.BackColor = Color.Black;
        txtTempo.ForeColor = Color.Lime;
        txtTempo.TextChanged += TxtTempo_TextChanged;
        this.Controls.Add(txtTempo);

        txtPotencia = new TextBox();
        txtPotencia.Location = new Point(200, 30);
        txtPotencia.Width = 120;
        txtPotencia.Font = new Font("Consolas", 14, FontStyle.Bold);
        txtPotencia.BackColor = Color.Black;
        txtPotencia.ForeColor = Color.Lime;
        txtPotencia.TextAlign = HorizontalAlignment.Center;
        txtPotencia.KeyPress += TxtPotencia_KeyPress;
        txtPotencia.TextChanged += TxtPotencia_TextChanged;
        this.Controls.Add(txtPotencia);

        #region LABEL PROCESSO
        lblProcesso = new Label();
        lblProcesso.BackColor = Color.Black;
        lblProcesso.ForeColor = Color.Lime;
        lblProcesso.Font = new Font("Consolas", 12F, FontStyle.Bold);
        lblProcesso.AutoSize = false;
        lblProcesso.Left = txtTempo.Left;
        lblProcesso.Top = txtTempo.Bottom + 10;
        lblProcesso.Width = txtPotencia.Right - txtTempo.Left;
        lblProcesso.Height = 30;
        lblProcesso.TextAlign = ContentAlignment.MiddleLeft;
        this.Controls.Add(lblProcesso);
        #endregion

        #region BOTÕES PROGRAMAS MICROONDAS

        Button BtnPipoca = new Button();
        Button BtnLeite = new Button();
        Button BtnBoi = new Button();
        Button BtnFrango = new Button();
        Button BtnFeijao = new Button();

        Button[] botoesPrograma = new Button[]
        {
        BtnPipoca, BtnLeite, BtnBoi, BtnFrango, BtnFeijao
        };

        string[] textos =
        {
        "Pipoca",
        "Leite",
        "Carnes de Boi",
        "Frango",
        "Feijão"
    };

        int startX = 50;
        int startY = lblProcesso.Bottom + 20;
        int largura = 110;
        int altura = 35;

        for (int i = 0; i < botoesPrograma.Length; i++)
        {
            var btn = botoesPrograma[i];

            btn.Text = textos[i];
            btn.Size = new Size(largura, altura);
            btn.Location = new Point(startX, startY);

            btn.BackColor = Color.FromArgb(40, 40, 40);
            btn.ForeColor = Color.Lime;
            btn.Font = new Font("Segoe UI", 8, FontStyle.Bold);

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = Color.Lime;
            btn.FlatAppearance.BorderSize = 1;

            btn.MouseEnter += (s, e) =>
            {
                btn.BackColor = Color.Lime;
                btn.ForeColor = Color.Black;
            };

            btn.MouseLeave += (s, e) =>
            {
                btn.BackColor = Color.FromArgb(40, 40, 40);
                btn.ForeColor = Color.Lime;
            };

            btn.Click += (s, e) =>
            {

                ExecutarPrograma(btn.Text);
            };

            this.Controls.Add(btn);

            startX += largura + 10;

            if (i == 2)
            {
                startX = 50;
                startY += altura + 10;
            }
        }

        #endregion

        #region BOTÕES NUMÉRICOS

        botoesNumericos = new Button[10];

        int x = 50, y = startY + 100;

        for (int i = 1; i <= 9; i++)
        {
            botoesNumericos[i] = new Button();
            botoesNumericos[i].Text = i.ToString();
            botoesNumericos[i].Size = new Size(55, 55);
            botoesNumericos[i].Location = new Point(x, y);

            botoesNumericos[i].BackColor = Color.FromArgb(30, 30, 30);
            botoesNumericos[i].ForeColor = Color.White;
            botoesNumericos[i].FlatStyle = FlatStyle.Flat;
            botoesNumericos[i].Font = new Font("Segoe UI", 12, FontStyle.Bold);

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, 55, 55);
            botoesNumericos[i].Region = new Region(path);

            botoesNumericos[i].Click += Numero_Click;

            this.Controls.Add(botoesNumericos[i]);

            x += 65;

            if (i % 3 == 0)
            {
                x = 50;
                y += 65;
            }
        }

        botoesNumericos[0] = new Button();
        botoesNumericos[0].Text = "0";
        botoesNumericos[0].Size = new Size(55, 55);
        botoesNumericos[0].Location = new Point(115, y);

        botoesNumericos[0].BackColor = Color.FromArgb(30, 30, 30);
        botoesNumericos[0].ForeColor = Color.White;
        botoesNumericos[0].FlatStyle = FlatStyle.Flat;
        botoesNumericos[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

        GraphicsPath path0 = new GraphicsPath();
        path0.AddEllipse(0, 0, 55, 55);
        botoesNumericos[0].Region = new Region(path0);

        botoesNumericos[0].Click += Numero_Click;

        this.Controls.Add(botoesNumericos[0]);

        #endregion

        #region BOTÕES AÇÃO

        btnIniciar = new Button();
        btnIniciar.Text = "INICIAR";
        btnIniciar.Size = new Size(120, 35);
        btnIniciar.Location = new Point(50, y + 120);
        btnIniciar.BackColor = Color.Green;
        btnIniciar.ForeColor = Color.White;
        btnIniciar.Click += BtnIniciar_Click;
        this.Controls.Add(btnIniciar);

        Button btnParar = new Button();
        btnParar.Text = "PAUSAR/CANCELAR";
        btnParar.Size = new Size(120, 35);
        btnParar.Location = new Point(200, y + 120);
        btnParar.BackColor = Color.White;
        btnParar.ForeColor = Color.Red;
        btnParar.Click += BtnParar_Click;
        this.Controls.Add(btnParar);

        #endregion
    }
}
 
#endregion
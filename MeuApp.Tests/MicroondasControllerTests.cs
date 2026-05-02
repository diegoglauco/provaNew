using Xunit;
using MeuApp; // ajuste se necessário


public class MicroondasControllerTests
{
    // 🔥 1. NormalizarTempo
    [Theory]
    [InlineData("1:2:3", "01:02:03")]
    [InlineData("99:99:99", "59:59:59")]
    [InlineData("", "00:00:00")]
    [InlineData(null, "00:00:00")]
    public void NormalizarTempo_DeveCorrigirFormato(string entrada, string esperado)
    {
        var resultado = MicroondasController.NormalizarTempo(entrada);

        Assert.Equal(esperado, resultado);
    }

    // 🔥 2. Iniciar
    [Fact]
    public void Iniciar_DeveRetornarTextoCorreto()
    {
        var model = new MicroondasModel
        {
            Tempo = "00:00:30",
            Potencia = "5"
        };

        var controller = new MicroondasController(model);

        var resultado = controller.Iniciar(model);

        Assert.Equal("Tempo: 00:00:30, Potência: 5", resultado);
    }

    // 🔥 3. AtualizarProcesso
    [Fact]
    public void AtualizarProcesso_DeveAdicionarPontos()
    {
        var controller = new MicroondasController(null);

        var resultado = controller.AtualizarProcesso("", 2, 50);

        Assert.Equal(".. ", resultado);
    }

    // 🔥 4. TextoFinal
    [Fact]
    public void TextoFinal_DeveRetornarMensagem()
    {
        var controller = new MicroondasController(null);

        var resultado = controller.TextoFinal();

        Assert.Equal("Aquecimento Concluído", resultado);
    }
}
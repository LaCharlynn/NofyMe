using NofyMe.Services;

namespace NofyMe.Tests;

public class StartupArgsTests
{
    [Theory]
    [InlineData("--startup")]
    [InlineData("-startup")]
    [InlineData("/startup")]
    [InlineData("--hidden")]
    [InlineData("--background")]
    [InlineData("--STARTUP")]
    public void Argumento_de_segundo_plano_e_reconhecido(string arg)
    {
        Assert.True(StartupArgs.IsStartupLaunch([arg]));
    }

    [Fact]
    public void Sem_argumentos_mostra_a_janela()
    {
        Assert.False(StartupArgs.IsStartupLaunch(Array.Empty<string>()));
    }

    [Theory]
    [InlineData("--show")]
    [InlineData("startup")]
    [InlineData("")]
    public void Abertura_normal_mostra_a_janela(string arg)
    {
        Assert.False(StartupArgs.IsStartupLaunch([arg]));
    }

    [Fact]
    public void Comando_do_registro_usa_o_caminho_atual_e_o_argumento()
    {
        var cmd = AutoStartService.BuildCommand(@"C:\Program Files\NofyMe\NofyMe.exe");

        Assert.Equal("\"C:\\Program Files\\NofyMe\\NofyMe.exe\" --startup", cmd);
    }
}

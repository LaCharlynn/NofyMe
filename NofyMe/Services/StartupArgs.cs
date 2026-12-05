namespace NofyMe.Services;

/// <summary>
/// Argumentos de linha de comando reconhecidos na abertura do app.
/// </summary>
public static class StartupArgs
{
    /// <summary>Argumento gravado na entrada de inicialização do Windows.</summary>
    public const string StartupFlag = "--startup";

    // Aceita variações usadas por atalhos/instaladores antigos. O importante é
    // que qualquer uma delas abra o app só na bandeja, sem mostrar a janela.
    private static readonly string[] HiddenFlags =
    [
        StartupFlag,
        "-startup",
        "/startup",
        "--hidden",
        "--background",
    ];

    /// <summary>
    /// Verdadeiro quando o processo foi aberto pedindo início em segundo plano
    /// (pelo Windows ou por um atalho), sem exibir a janela principal.
    /// </summary>
    public static bool IsStartupLaunch(IEnumerable<string> args) =>
        args.Any(arg => HiddenFlags.Contains(arg, StringComparer.OrdinalIgnoreCase));
}

namespace Evaluaciones.Services;

/// <summary>Guarda los errores (nivel Error o mayor) en App_Data/logs/errores-AAAAMMDD.log para poder revisarlos después.</summary>
public sealed class ArchivoErroresProvider(string carpeta) : ILoggerProvider
{
    static readonly object Candado = new();
    public ILogger CreateLogger(string categoria) => new Registro(carpeta, categoria);
    public void Dispose() { }

    sealed class Registro(string carpeta, string categoria) : ILogger
    {
        public IDisposable? BeginScope<T>(T estado) where T : notnull => null;
        public bool IsEnabled(LogLevel nivel) => nivel >= LogLevel.Error || (nivel >= LogLevel.Warning && (categoria.Contains("Components") || categoria.Contains("CorreoService")));
        public void Log<T>(LogLevel nivel, EventId id, T estado, Exception? ex, Func<T, Exception?, string> formato)
        {
            if (!IsEnabled(nivel)) return;
            try
            {
                Directory.CreateDirectory(carpeta);
                var texto = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {nivel} {categoria}{Environment.NewLine}{formato(estado, ex)}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}";
                lock (Candado) File.AppendAllText(Path.Combine(carpeta, $"errores-{DateTime.Now:yyyyMMdd}.log"), texto);
            }
            catch { }
        }
    }
}

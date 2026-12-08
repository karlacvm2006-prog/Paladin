using Application.Abstractions;

namespace Presentation.Security;

public sealed class EntornoAplicacion : IEntornoAplicacion
{
    private readonly IHostEnvironment _hostEnvironment;

    public EntornoAplicacion(IHostEnvironment hostEnvironment)
    {
        _hostEnvironment = hostEnvironment;
    }

    public bool EsDesarrollo => _hostEnvironment.IsDevelopment();
}

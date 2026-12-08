using Application.Abstractions;
using Domain.Entities;

namespace Application.Features.Login.SolicitarRecuperacionContraseña;

public class SolicitarRecuperacionContraseñaUseCase
{
    private const string MensajeGenerico = "Si el correo existe y está activo, se ha generado un token de recuperación.";

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ITokenRecuperacionRepository _tokenRecuperacionRepository;
    private readonly IGeneradorTokens _generadorTokens;
    private readonly IEntornoAplicacion _entornoAplicacion;
    private readonly IUnitOfWork _unitOfWork;

    public SolicitarRecuperacionContraseñaUseCase(
        IUsuarioRepository usuarioRepository,
        ITokenRecuperacionRepository tokenRecuperacionRepository,
        IGeneradorTokens generadorTokens,
        IEntornoAplicacion entornoAplicacion,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _tokenRecuperacionRepository = tokenRecuperacionRepository;
        _generadorTokens = generadorTokens;
        _entornoAplicacion = entornoAplicacion;
        _unitOfWork = unitOfWork;
    }

    public async Task<SolicitarRecuperacionContraseñaResponse> Ejecutar(
        SolicitarRecuperacionContraseñaRequest request,
        CancellationToken ct = default)
    {
        var correoNormalizado = Personal.NormalizarCorreo(request.Correo);

        var usuario = await _usuarioRepository.ObtenerPorCorreoConDatos(correoNormalizado, ct);

        if (usuario is null || !usuario.Activo || !usuario.Personal.Activo || usuario.InhabilitadoPorFaltas)
        {
            return new SolicitarRecuperacionContraseñaResponse(
                MensajeGenerico,
                string.Empty,
                DateTime.UtcNow
            );
        }

        var ahora = DateTime.UtcNow;
        await _tokenRecuperacionRepository.InvalidarTokensActivosDeUsuario(usuario.Id, ahora, ct);

        var (tokenPlano, tokenHash, expiraEn) = _generadorTokens.GenerarTokenRecuperacion();
        var entidadToken = TokenRecuperacion.Crear(usuario.Id, tokenHash, expiraEn);

        _tokenRecuperacionRepository.Agregar(entidadToken);
        await _unitOfWork.SaveChangesAsync(ct);

        return new SolicitarRecuperacionContraseñaResponse(
            MensajeGenerico,
            _entornoAplicacion.EsDesarrollo ? tokenPlano : string.Empty,
            expiraEn
        );
    }
}

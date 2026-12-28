using System.Text.RegularExpressions;
using Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using MySqlConnector;

namespace Infrastructure.Persistence.Translators;

public static class DatabaseExceptionTranslator
{
    private static readonly Regex IndiceRegex = new(@"for key '([^']+)'", RegexOptions.Compiled);

    public static void Traducir(DbUpdateException ex)
    {
        if (ex is DbUpdateConcurrencyException)
            throw new ConflictoException("Otra petición cambió este registro; reintente la operación.");

        if (ex.InnerException is not MySqlException mariadb)
            return;

        var indice = ObtenerIndice(mariadb.Message);
        var entry = LocalizarEntry(ex, indice);
        var recurso = entry?.Entity.GetType().Name.ToLowerInvariant() ?? "registro";

        switch (mariadb.Number)
        {
            case 1062:
                var propiedad = ObtenerPropiedad(entry, indice);
                var campo = propiedad?.GetColumnName() ?? "registro";
                var valor = propiedad is null
                    ? string.Empty
                    : entry!.Property(propiedad.Name).CurrentValue?.ToString() ?? string.Empty;

                throw new DuplicadoException(campo, valor, recurso);

            case 1451:
                throw new ConflictoException(
                    $"No se puede eliminar {recurso} porque tiene registros relacionados.");

            case 1452:
                throw new ConflictoException(
                    $"No se puede guardar {recurso} porque el registro relacionado no existe.");

            case 1205:
            case 1213:
                throw new ConflictoException(
                    "Conflicto de concurrencia en la base de datos; reintente la operación.");
        }
    }

    private static EntityEntry? LocalizarEntry(DbUpdateException ex, string? indice)
    {
        if (indice is not null)
        {
            var entry = ex.Entries.FirstOrDefault(e =>
                e.Metadata.GetIndexes().Any(i =>
                    string.Equals(i.GetDatabaseName(), indice, StringComparison.OrdinalIgnoreCase)));

            if (entry is not null)
                return entry;
        }

        return ex.Entries.FirstOrDefault();
    }

    private static string? ObtenerIndice(string mensaje)
    {
        var coincidencia = IndiceRegex.Match(mensaje);

        return coincidencia.Success
            ? coincidencia.Groups[1].Value.Split('.').Last()
            : null;
    }

    private static IReadOnlyProperty? ObtenerPropiedad(EntityEntry? entry, string? indice)
    {
        if (entry is null || indice is null)
            return null;

        return entry.Metadata.GetIndexes()
            .FirstOrDefault(i =>
                string.Equals(i.GetDatabaseName(), indice, StringComparison.OrdinalIgnoreCase))?
            .Properties.FirstOrDefault();
    }
}

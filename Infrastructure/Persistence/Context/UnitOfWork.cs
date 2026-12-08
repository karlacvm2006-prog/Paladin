using Application.Abstractions;
using Infrastructure.Persistence.Translators;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await _context.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            DatabaseExceptionTranslator.Traducir(ex);
            throw;
        }
    }
}

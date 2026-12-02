using Microsoft.EntityFrameworkCore;
using Qaryati.Application.Imports;
using Qaryati.Domain.Villages;
using Qaryati.Domain.Population;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.Imports;

public class ImportBatchRepository : IImportBatchRepository
{
    private readonly QaryatiDbContext _context;

    public ImportBatchRepository(QaryatiDbContext context)
    {
        _context = context;
    }

    public async Task InsertVillagesAsync(
        IReadOnlyCollection<Village> villages,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.Villages.AddRangeAsync(
                villages, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }

    public async Task InsertPopulationRecordsAsync(
        IReadOnlyCollection<PopulationRecord> records,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.PopulationRecords.AddRangeAsync(
                records, cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            _context.ChangeTracker.Clear();
        }
    }
}

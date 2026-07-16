using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class FakePedalRepository : IPedalRepository
{
    public List<Pedal> SavedPedals { get; } = new();

    public CancellationToken? LastCancellationToken { get; private set; }

    public Task AddAsync(Pedal pedal, CancellationToken cancellationToken)
    {
        LastCancellationToken = cancellationToken;
        SavedPedals.Add(pedal);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Pedal>> GetAllAsync(CancellationToken cancellationToken)
    {
        LastCancellationToken = cancellationToken;
        return Task.FromResult<IReadOnlyList<Pedal>>(SavedPedals.ToList());
    }

    public Task<Pedal?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        LastCancellationToken = cancellationToken;
        var pedal = SavedPedals.FirstOrDefault(p => p.Id == id);
        return Task.FromResult(pedal);
    }
}

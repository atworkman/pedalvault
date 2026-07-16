using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public interface IPedalRepository
{
    Task AddAsync(Pedal pedal, CancellationToken cancellationToken);

    Task<IReadOnlyList<Pedal>> GetAllAsync(CancellationToken cancellationToken);

    Task<Pedal?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}

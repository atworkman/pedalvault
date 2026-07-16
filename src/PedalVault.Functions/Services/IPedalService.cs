using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public interface IPedalService
{
    Task<PedalCreationResult> AddPedal(AddPedalRequest request, CancellationToken cancellationToken);

    Task<IReadOnlyList<Pedal>> GetAllPedals(CancellationToken cancellationToken);

    Task<Pedal?> GetPedalById(Guid id, CancellationToken cancellationToken);
}

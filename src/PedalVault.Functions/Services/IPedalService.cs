using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public interface IPedalService
{
    PedalCreationResult AddPedal(AddPedalRequest request);
}

using Hartmann_Doc.Model.DTO;

namespace Hartmann_Doc.Interfaces
{
    public interface IEmergencyService
    {
        Task<EmergencyResponseDTO> GetEmergencyInformation(EmergencyInputDTO data);
    }
}

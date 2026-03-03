using Hartmann_Doc.Model.DTO;

namespace Hartmann_Doc.Interfaces
{
    public interface ICAPService
    {
        Task<CAPInformationResponseDTO> GetCAPInformation();
    }
}

using Hartmann_Doc.Interfaces;
using Hartmann_Doc.Model.DTO;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace Hartmann_Doc.Tools;

[McpServerToolType]
public class EmergencyTool
{
    private readonly IEmergencyService _emergencyService;
    private readonly ICAPService _capService;

    public EmergencyTool(IEmergencyService emergency, ICAPService capService)
    {
        _emergencyService = emergency;
        _capService = capService;
    }

    [McpServerTool, Description("Returns up to 3 closest medical centers within 20km using Nokia + Gemini.")]
    public Task<CAPInformationResponseDTO> get_cap_information()
    {
        return _capService.GetCAPInformation();
    }
       

    [McpServerTool, Description("Analyzes symptoms and returns triage evaluation.")]
    public Task<EmergencyResponseDTO> analyze_emergency(EmergencyInputDTO input)
    {
        return _emergencyService.GetEmergencyInformation(input);
    }
}
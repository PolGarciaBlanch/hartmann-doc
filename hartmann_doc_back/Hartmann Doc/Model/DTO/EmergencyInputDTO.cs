namespace Hartmann_Doc.Model.DTO
{
    public class EmergencyInputDTO
    {
        public required string SymptomsDescription { get; set; }

        public Patient? Patient { get; set; }

        public required bool IsForMe { get; set; }

    }
}

namespace Hartmann_Doc.Model.DTO
{
    public class EmergencyResponseDTO
    {
        public int ScoreNumber { get; set; }

        public string SymptomsDescription { get; set; }

        public string AIRecomendation { get; set; }

        public bool MayBeContagious { get; set; }

        public Patient Patient { get; set; }
    }
}

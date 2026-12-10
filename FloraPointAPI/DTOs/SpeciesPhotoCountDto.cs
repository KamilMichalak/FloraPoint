namespace FloraPointAPI.DTOs
{
    public class SpeciesPhotoCountDto
    {
        public string Species { get; set; } = string.Empty;
        public string? Month { get; set; }
        public int Count { get; set; }
    }
}
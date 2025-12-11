using System.ComponentModel.DataAnnotations;

namespace Demo_WebAPI_02.DTO
{
    public class PlanetResponseDto
    {
        public int Id { get; set; }
        public required string Name {  get; set; }
        public required string Description { get; set; }
        public int NbMoon { get; set; }
        public DateTime DiscoveryDate { get; set; }

    }

    public class PlanetItemResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class PlanetRequestDto
    {
        [Required(ErrorMessage ="You need to give the Planet name!")]
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required int NbMoon { get; set; }
        public DateTime DiscoveryDate { get; set; }
        public int SolarSystemId {  get; set; }

    }
}

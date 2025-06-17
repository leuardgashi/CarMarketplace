using System.Text.Json.Serialization;

namespace CarMarketplace.Dto
{
    public class RoleDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}

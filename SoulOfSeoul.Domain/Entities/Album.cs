using SoulOfSeoul.Domain.Emuns;

namespace SoulOfSeoul.Domain.Entities
{
    public class Album
    {
        public Guid Id { get; set; }
        public string? Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string TitleFa { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CoverImagePath { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public AlbumType Type { get; set; }
        public bool IsPublished { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Guid ArtistId { get; set; }
        public virtual Artist Artist { get; set; } = null!;

        public virtual ICollection<Track> Tracks { get; set; } = new List<Track>();
    }
}

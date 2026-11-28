namespace SoulOfSeoul.Application.DTOs.Story
{
    public class StoryListItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string CoverUrl { get; set; } = string.Empty;
        public string ContentUrl { get; set; } = string.Empty;
        public bool IsVideo { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}

namespace SoulOfSeoul.Application.DTOs.Contact
{
    public sealed record PagedResult<T>(
     IReadOnlyList<T> Items,
     int TotalCount,
     int PageNumber,
     int PageSize)
    {
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
        public bool HasPrevious => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
}

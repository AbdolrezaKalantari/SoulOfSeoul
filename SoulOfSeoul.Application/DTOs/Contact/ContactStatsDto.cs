namespace SoulOfSeoul.Application.DTOs.Contact
{
    public sealed record ContactStatsDto(int New, int Read, int Replied)
    {
        public int Total => New + Read + Replied;
    }

}

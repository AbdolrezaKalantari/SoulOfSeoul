namespace SoulOfSeoul.Application.Interfaces;

public interface IMaintenanceJobs
{
    Task<Result> DeleteExpiredStoriesAsync();
}

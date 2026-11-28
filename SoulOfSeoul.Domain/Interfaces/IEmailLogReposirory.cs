using SoulOfSeoul.Domain.Entities;

namespace SoulOfSeoul.Domain.Interfaces
{
    public interface IEmailLogReposirory
    {
        Task AddAsync(EmailLog log, CancellationToken cancellationToken = default);
        void Update(EmailLog emailLog);
        Task<EmailLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<EmailLog>> GetPendingEmailsToProcessAsync(int batchSize, CancellationToken cancellationToken = default);
    }
}

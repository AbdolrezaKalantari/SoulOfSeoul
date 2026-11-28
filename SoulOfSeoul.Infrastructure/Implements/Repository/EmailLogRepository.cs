using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Emuns;
using SoulOfSeoul.Domain.Entities;
using SoulOfSeoul.Domain.Interfaces;
using SoulOfSeoul.Infrastructure.AppContext;

namespace SoulOfSeoul.Infrastructure.Implements.Repository
{
    public class EmailLogRepository(SoulOfSeoulContext context) : IEmailLogReposirory
    {
        public async Task AddAsync(EmailLog log, CancellationToken cancellationToken = default)
        {
            await context.EmailLogs.AddAsync(log, cancellationToken);
        }

        public async Task<EmailLog?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await context.EmailLogs.FindAsync(new object?[] { id }, cancellationToken);
        }

        public async Task<IEnumerable<EmailLog>> GetPendingEmailsToProcessAsync(int batchSize, CancellationToken cancellationToken = default)
        {
            return await context.EmailLogs
                 .Where(x => x.Status == EmailStatus.Pending)
                 .OrderBy(e => e.CreatedAt)
                 .Take(batchSize).ToListAsync(cancellationToken);
        }

        public void Update(EmailLog emailLog)
        {
            context.EmailLogs.Update(emailLog);
        }
    }
}

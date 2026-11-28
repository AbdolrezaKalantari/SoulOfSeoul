using Microsoft.EntityFrameworkCore;
using SoulOfSeoul.Domain.Entities;
using System.Reflection;

namespace SoulOfSeoul.Infrastructure.AppContext
{
    public class SoulOfSeoulContext : DbContext
    {
        public SoulOfSeoulContext(DbContextOptions<SoulOfSeoulContext> options) : base(options) { }


        #region Db Sets

        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Token> Tokens { get; set; }
        public virtual DbSet<EmailLog> EmailLogs { get; set; }
        public virtual DbSet<Contact> Contacts { get; set; }
        public virtual DbSet<Story> Stories { get; set; }
        public virtual DbSet<Artist> Artists { get; set; }
        public virtual DbSet<Album> Albums { get; set; }
        public virtual DbSet<Track> Tracks { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}

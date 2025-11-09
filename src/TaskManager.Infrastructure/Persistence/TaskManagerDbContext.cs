using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Aggregates;

namespace TaskManager.Infrastructure.Persistence
{
    public class TaskManagerDbContext : DbContext
    {
        public DbSet<Tarefa> Tarefas { get; set; }

        public TaskManagerDbContext(DbContextOptions<TaskManagerDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Tarefa>(b =>
            {
                b.HasKey(t => t.Id);

                b.Property(t => t.Titulo)
                    .IsRequired()
                    .HasMaxLength(200);

                b.Property(t => t.Descricao)
                    .HasMaxLength(1000);

                b.Ignore(t => t.DomainEvents);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

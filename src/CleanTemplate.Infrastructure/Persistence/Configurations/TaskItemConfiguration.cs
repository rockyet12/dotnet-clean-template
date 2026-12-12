using CleanTemplate.Domain.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CleanTemplate.Infrastructure.Persistence.Configurations;

public sealed class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    // SQLite no ordena por DateTimeOffset. Guardar los ticks UTC permite
    // ordenar y comparar en la base sin traer las filas a memoria.
    private static readonly ValueConverter<DateTimeOffset, long> UtcTicksConverter = new(
        value => value.UtcTicks,
        ticks => new DateTimeOffset(ticks, TimeSpan.Zero));

    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(task => task.Id);

        builder.Property(task => task.Title)
            .HasConversion(title => title.Value, value => TaskTitle.Create(value))
            .HasMaxLength(TaskTitle.MaxLength)
            .IsRequired();

        builder.Property(task => task.Description)
            .HasMaxLength(1000);

        builder.Property(task => task.IsCompleted)
            .IsRequired();

        builder.Property(task => task.CreatedAt)
            .HasConversion(UtcTicksConverter)
            .IsRequired();

        builder.Property(task => task.CompletedAt)
            .HasConversion(UtcTicksConverter);
    }
}

namespace CleanTemplate.Application.Abstractions;

/// <summary>Puerto para confirmar los cambios de una operación como una sola unidad.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

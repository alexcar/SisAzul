using SisAzul.Application.DTOs;

namespace SisAzul.Application.Interfaces;

public interface IServiceOrderService
{
    Task<Result> OpenAsync(string description, CancellationToken cancellationToken = default);
    Task ScheduleAsync(Guid id, DateTime scheduledAt, CancellationToken cancellationToken = default);
    Task StartAsync(Guid id, CancellationToken cancellationToken = default);
    Task CompleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task FinalizeAsync(Guid id, CancellationToken cancellationToken = default);
    Task CancelAsync(Guid id, CancellationToken cancellationToken = default);    
}

using SisAzul.Application.DTOs;
using SisAzul.Application.Interfaces;
using SisAzul.Domain.Entities;
using SisAzul.Domain.Interfaces;

namespace SisAzul.Application.Services;

public class ServiceOrderService(IUnitOfWork unitOfWork): IServiceOrderService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result> OpenAsync(string description, CancellationToken cancellationToken = default)
    {
        var order = new ServiceOrder
        {
            Description = description ?? string.Empty
        };

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);

        return Result.WithData(order.Id);
    }

    public async Task ScheduleAsync(Guid id, DateTime scheduledAt, CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrder(id, cancellationToken).ConfigureAwait(false);
        order.Schedule(scheduledAt);

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    public async Task StartAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrder(id, cancellationToken).ConfigureAwait(false);
        order.Start();

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    public async Task CompleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrder(id, cancellationToken).ConfigureAwait(false);
        order.Complete();

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    public async Task FinalizeAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrder(id, cancellationToken).ConfigureAwait(false);
        order.FinalizeOrder();

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    public async Task CancelAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await GetExistingOrder(id, cancellationToken).ConfigureAwait(false);
        order.Cancel();

        await UpdateAndSaveChangeAsync(order, cancellationToken).ConfigureAwait(false);
    }
    
    private async Task UpdateAndSaveChangeAsync(ServiceOrder order, CancellationToken cancellationToken)
    {
        await _unitOfWork.ServiceOrders.UpdateAsync(order, cancellationToken).ConfigureAwait(false);
        await _unitOfWork.ServiceOrders.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<ServiceOrder> GetExistingOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.ServiceOrders.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new KeyNotFoundException($"Ordem de serviço com ID {id} não encontrada.");
        }

        order.InitializeStateFromPersisted();

        return order;
    }    
}

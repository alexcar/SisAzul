namespace SisAzul.Domain.Entities.States;

public sealed class InProgressState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.InProgress;

    public override void Complete(ServiceOrder order)
    {
        order.CompletedAt = DateTime.UtcNow;
        order.SetState(new CompletedState());
    }

    public override void Cancel(ServiceOrder order)
    {
        order.SetState(new CancelledState());
    }
}

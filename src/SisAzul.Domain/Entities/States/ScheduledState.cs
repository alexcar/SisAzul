namespace SisAzul.Domain.Entities.States;

public sealed class ScheduledState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.Scheduled;

    public override void Start(ServiceOrder order)
    {
        order.StartedAt = DateTime.UtcNow;
        order.SetState(new InProgressState());
    }

    public override void Cancel(ServiceOrder order)
    {
        order.SetState(new CancelledState());
    }
}

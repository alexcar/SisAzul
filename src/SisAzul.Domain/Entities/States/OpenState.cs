namespace SisAzul.Domain.Entities.States;

public sealed class OpenState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.Open;

    public override void Schedule(ServiceOrder order, DateTime scheduledDate)
    {
        order.ScheduledAt = scheduledDate;
        order.SetState(new ScheduledState());
    }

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

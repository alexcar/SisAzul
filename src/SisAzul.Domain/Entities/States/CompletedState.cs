namespace SisAzul.Domain.Entities.States;

public sealed class CompletedState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.Completed;

    public override void Finalize(ServiceOrder order)
    {
        order.ClosedAt = DateTime.UtcNow;
        order.SetState(new ClosedState());
    }

    public override void Cancel(ServiceOrder order)
    {
        ThrowInvalidTransition(nameof(Cancel));
    }
}

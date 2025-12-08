namespace SisAzul.Domain.Entities.States;

public sealed class CancelledState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.Cancelled;
    
}

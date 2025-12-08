namespace SisAzul.Domain.Entities.States;

public sealed class ClosedState : ServiceOrderStateBase
{
    public override string Name => ServiceOrderStateNames.Closed;
    
}

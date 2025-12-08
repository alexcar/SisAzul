namespace SisAzul.Domain.Interfaces;

public interface INullObject<T> where T : class
{
    // Null Object Pattern
    static abstract T Empty();
}

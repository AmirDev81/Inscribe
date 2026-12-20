namespace Inscribe.Map
{
    public interface IKeyHolder
    {
        System.Collections.Generic.IReadOnlyCollection<KeyData> HeldKeys { get; }
    }
}
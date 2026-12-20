namespace Inscribe.Core
{
    public static class UpgradedStatModifier
    {
        public static StatModifier GetModifier(Stat stat, ModifierType modifierType, float amount)
            => modifierType == ModifierType.Flat ? new FlatModifier(stat, amount) : new PercentageModifier(stat, amount);
    }
}
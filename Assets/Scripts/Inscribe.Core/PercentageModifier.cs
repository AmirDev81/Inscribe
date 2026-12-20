namespace Inscribe.Core
{
    public class PercentageModifier : StatModifier
    {
        private float percentage;
        private float basePercentage;
        private float doublePercentage;
        public PercentageModifier(Stat stat, float amount) : base(stat)
        {
            basePercentage = amount;
            doublePercentage = amount * 2;
            percentage = basePercentage;
        }
        public override float Modify(float currentValue)
        {
            return currentValue * (1f + percentage);
        }
        public override void DoubleBonus()
        {
            percentage = doublePercentage;
            stat.MakeDirty();
        }
        public override void Normalize()
        {
            percentage = basePercentage;
            stat.MakeDirty();
        }
    }
}
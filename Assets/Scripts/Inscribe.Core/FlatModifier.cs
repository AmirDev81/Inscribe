namespace Inscribe.Core
{
    public class FlatModifier : StatModifier
    {
        private float amount;
        private float baseAmount;
        private float doubleAmount;

        public FlatModifier(Stat stat, float amount) : base(stat)
        {
            baseAmount = amount;
            doubleAmount = amount * 2;
            this.amount = baseAmount;
        }
        public override float Modify(float currentValue)
        {
            return currentValue + amount;
        }
        public override void DoubleBonus()
        {
            amount = doubleAmount;
            stat.MakeDirty();
        }
        public override void Normalize()
        {
            amount = baseAmount;
            stat.MakeDirty();
        }
    }
}
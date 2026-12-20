namespace Inscribe.Core
{
    public abstract class StatModifier
    {
        protected readonly Stat stat;
        protected StatModifier(Stat stat)
        {
            this.stat = stat;
        }

        public void Apply()
        {
            stat.AddModifier(this);
        }

        public void Remove()
        {
            stat.RemoveModifier(this);
        }
        public abstract float Modify(float currentValue);
        public abstract void DoubleBonus();
        public abstract void Normalize();
    }
}
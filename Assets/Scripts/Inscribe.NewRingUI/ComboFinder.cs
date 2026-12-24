using System.Collections.Generic;
namespace Inscribe.NewRingUI
{
    public class ActiveCombo
    {
        public ComboData Data;
        public bool IsFront;
        public readonly HashSet<int> Slots = new HashSet<int>();
    }

    public static class ComboFinder
    {
        // A combo is listed once, even if several neighbor pairs form it.
        public static List<ActiveCombo> Find(ShapeRing ring, IReadOnlyList<ComboData> combos)
        {
            List<ActiveCombo> result = new List<ActiveCombo>();

            foreach (ComboData combo in combos)
            {
                ActiveCombo active = null;

                for (int i = 0; i < ShapeRing.SlotCount; i++)
                {
                    int next = (i + 1) % ShapeRing.SlotCount;

                    if (!Matches(combo, ring.Get(i), ring.Get(next)))
                    {
                        continue;
                    }

                    if (active == null)
                    {
                        active = new ActiveCombo { Data = combo };
                        result.Add(active);
                    }

                    active.Slots.Add(i);
                    active.Slots.Add(next);

                    // Slot 0 is the Front slot.
                    if (i == 0 || next == 0)
                    {
                        active.IsFront = true;
                    }
                }
            }

            return result;
        }

        private static bool Matches(ComboData combo, ShapeData first, ShapeData second)
        {
            if (first == null || second == null)
            {
                return false;
            }

            return (first == combo.ShapeA && second == combo.ShapeB)
                || (first == combo.ShapeB && second == combo.ShapeA);
        }
    }

}

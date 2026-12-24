using Inscribe.ComboLogic;
using Inscribe.Shapes;

namespace Inscribe.NewRingUI
{
    public class RingSlotState : IComboSlot
    {
        public int Index { get; }
        public ShapeData Data { get; private set; }

        public Shape shape => Data?.shape;

        public bool HasQuestionMark { get; private set; }

        public RingSlotState(int index)
        {
            Index = index;
        }

        public void SetData(ShapeData data)
        {
            Data = data;
        }

        public void setQuestionMark(bool toggle)
        {
            HasQuestionMark = toggle;
        }
    }
}

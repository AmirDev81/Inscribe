using Inscribe.Shapes;
using Inscribe.Core;
namespace Inscribe.ComboLogic
{
    public interface IComboSlot
    {
        Shape shape { get; }
        int Index { get; }
        void setQuestionMark(bool toggle);
    }
}
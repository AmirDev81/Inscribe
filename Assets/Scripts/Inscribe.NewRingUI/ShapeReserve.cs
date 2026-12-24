using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;

namespace Inscribe.NewRingUI
{
    public class ShapeReserve : Singleton<ShapeReserve>
    {
        public const int Capacity = 3;
        private readonly List<ShapeData> shapes = new List<ShapeData>();
        public event Action Changed;
        public IReadOnlyList<ShapeData> Shapes => shapes;
        public int NewIndex { get; private set; } = -1;
        public ShapeData TransferForInstall(int index, ShapeData displacedShape)
        {
            if (index < 0 || index >= shapes.Count)
                throw new ArgumentOutOfRangeException(nameof(index));

            ShapeData selectedShape = shapes[index];

            // Remove the selected shape first, freeing one reserve slot.
            shapes.RemoveAt(index);

            // Keep the NEW marker pointing at the correct item.
            if (index == NewIndex)
                NewIndex = -1;
            else if (index < NewIndex)
                NewIndex--;

            // Return the displaced shape to the reserve.
            if (displacedShape != null)
                shapes.Add(displacedShape);

            Changed?.Invoke();

            return selectedShape;
        }
        public void Add(ShapeData shape)
        {
            if (shapes.Count == Capacity)
            {
                shapes.RemoveAt(0);
            }

            shapes.Add(shape);

            NewIndex = shapes.Count - 1;
            
            Changed?.Invoke();

            RingScreen.Instance.ToggleSelection(Shapes.Count - 1);
        }

        public void RemoveAt(int index)
        {
            shapes.RemoveAt(index);

            if (index == NewIndex)
                NewIndex = -1;
            else if (index < NewIndex)
                NewIndex--;

            Changed?.Invoke();

        }
        public void SetNewIndex(int index)
        {
            NewIndex = index;
        }
    }

}

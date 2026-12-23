using System;
using System.Collections.Generic;
using Inscribe.Shapes;
using Inscribe.Core;

namespace Inscribe.NewRingUI
{
    public class ShapeReserve : Singleton<ShapeReserve>
    {
        public const int Capacity = 3;
        private readonly List<ShapeData> shapes = new List<ShapeData>();
        public event Action Changed;
        public IReadOnlyList<ShapeData> Shapes => shapes;
        public int NewIndex { get; private set; } = -1;

        public void Add(ShapeData shape)
        {
            if (shapes.Count == Capacity)
            {
                shapes.RemoveAt(0);
            }

            shapes.Add(shape);
            NewIndex = shapes.Count - 1;
            Changed?.Invoke();
        }

        public void RemoveAt(int index)
        {
            shapes.RemoveAt(index);

            if (index == NewIndex)
            {
                NewIndex = -1;
            }
            else if (index < NewIndex)
            {
                NewIndex--;
            }

            Changed?.Invoke();
        }
    }

}

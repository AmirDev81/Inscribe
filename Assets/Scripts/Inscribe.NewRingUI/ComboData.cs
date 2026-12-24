using Inscribe.Shapes;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.NewRingUI
{
    public class ComboData
    {
        [SerializeField] private string displayName;
        [SerializeField] private ShapeData shapeA;
        [SerializeField] private ShapeData shapeB;
        [SerializeField] private string shortDescription;
        [SerializeField] private string heading;
        [SerializeField, TextArea] private string details;

        public string DisplayName => displayName;
        public ShapeData ShapeA => shapeA;
        public ShapeData ShapeB => shapeB;
        public string ShortDescription => shortDescription;
        public string Heading => heading;
        public string Details => details;

        public ComboData(string DisplayName, ShapeData shapeA, ShapeData shapeB, string shortDescription, string heading, string details)
        {
            this.displayName = DisplayName;
            this.shapeA = shapeA;
            this.shapeB = shapeB;
            this.shortDescription = shortDescription;
            this.heading = heading;
            this.details = details;
        }
    }
}

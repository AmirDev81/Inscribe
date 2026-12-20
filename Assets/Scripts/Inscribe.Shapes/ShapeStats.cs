using Inscribe.Core;
using UnityEngine;

namespace Inscribe.Shapes
{
    [CreateAssetMenu(fileName = "New Shape", menuName = "Geomering/New Shape")]
    public class ShapeStats : ScriptableObject
    {
        public AllStats statType;
        public ModifierType modifierType;
        public float amount;

    }
}